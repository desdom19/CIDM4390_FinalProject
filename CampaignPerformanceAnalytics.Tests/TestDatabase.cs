using CampaignPerformanceAnalytics.Services;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace CampaignPerformanceAnalytics.Tests;

/// <summary>
/// The campaign_analytics_test database, shared by every test in the "Test database" collection.
/// Construction is the guard: it fails, and so every test fails, unless the connection string
/// names exactly campaign_analytics_test. The real campaign_analytics database is never used.
/// </summary>
public sealed class TestDatabase
{
    public const string RequiredDatabaseName = "campaign_analytics_test";
    private const string ConnectionStringName = "TestConnection";

    private readonly string _connectionString;

    public TestDatabase()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<TestDatabase>()
            .Build();

        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not set in the test project's User Secrets. Set it with: "
                + $"dotnet user-secrets set \"ConnectionStrings:{ConnectionStringName}\" \"<connection string>\" "
                + "--project CampaignPerformanceAnalytics.Tests");

        var databaseName = new MySqlConnectionStringBuilder(connectionString).Database;
        if (!string.Equals(databaseName, RequiredDatabaseName, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Refusing to run: the test connection string names database '{databaseName}', "
                + $"but the tests only run against '{RequiredDatabaseName}'.");
        }

        _connectionString = connectionString;
    }

    public CsvImportService CreateImportService() => new(_connectionString);

    public DashboardService CreateDashboardService() => new(_connectionString);

    public UserService CreateUserService() => new(_connectionString);

    public CampaignService CreateCampaignService() => new(_connectionString);

    /// <summary>
    /// Inserts a Campaign straight into campaigns, on the Channel with the stored name <paramref name="channelName"/>
    /// (e.g. "search"), for cases an import can't make, such as a set ROI Goal. Returns its ID.
    /// </summary>
    public async Task<int> InsertCampaignAsync(
        string name, string channelName, DateOnly startDate, DateOnly endDate, decimal? roiGoal = null)
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand(
            """
            INSERT INTO campaigns (campaign_name, start_date, end_date, roi_goal, channel_id)
            SELECT @name, @start, @end, @roiGoal, channel_id FROM channels WHERE channel_name = @channel;
            """,
            connection);
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@start", startDate);
        command.Parameters.AddWithValue("@end", endDate);
        command.Parameters.AddWithValue("@roiGoal", roiGoal);
        command.Parameters.AddWithValue("@channel", channelName);
        var inserted = await command.ExecuteNonQueryAsync();
        if (inserted != 1)
        {
            throw new InvalidOperationException($"No Channel named '{channelName}' to insert Campaign '{name}' on.");
        }
        return checked((int)command.LastInsertedId);
    }

    /// <summary>
    /// Sets the ROI Goal (a ratio, e.g. 1.500 for 150%) of the Campaign named <paramref name="campaignName"/>
    /// straight in campaigns, for Campaigns an import made, since an import never sets a Goal.
    /// </summary>
    public async Task SetRoiGoalAsync(string campaignName, decimal? roiGoal)
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand(
            "UPDATE campaigns SET roi_goal = @roiGoal WHERE campaign_name = @name;", connection);
        command.Parameters.AddWithValue("@roiGoal", roiGoal);
        command.Parameters.AddWithValue("@name", campaignName);
        var updated = await command.ExecuteNonQueryAsync();
        if (updated != 1)
        {
            throw new InvalidOperationException($"Expected one Campaign named '{campaignName}', found {updated}.");
        }
    }

    /// <summary>Inserts one Daily Result straight into results, for the Campaign with ID <paramref name="campaignId"/>.</summary>
    public async Task InsertDailyResultAsync(int campaignId, StoredDailyResult result)
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand(
            """
            INSERT INTO results (result_date, spend, impressions, clicks, leads, revenue, campaign_id)
            VALUES (@date, @spend, @impressions, @clicks, @leads, @revenue, @campaignId);
            """,
            connection);
        command.Parameters.AddWithValue("@date", result.Date);
        command.Parameters.AddWithValue("@spend", result.Spend);
        command.Parameters.AddWithValue("@impressions", result.Impressions);
        command.Parameters.AddWithValue("@clicks", result.Clicks);
        command.Parameters.AddWithValue("@leads", result.Leads);
        command.Parameters.AddWithValue("@revenue", result.Revenue);
        command.Parameters.AddWithValue("@campaignId", campaignId);
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>Empties the users table. It has no link to the campaign tables.</summary>
    public Task EmptyUsersAsync() => ExecuteAsync("DELETE FROM users;");

    /// <summary>Empties results and campaigns. Channels are left alone.</summary>
    public async Task EmptyResultsAndCampaignsAsync()
    {
        // results first: it references campaigns.
        await ExecuteAsync("DELETE FROM results;");
        await ExecuteAsync("DELETE FROM campaigns;");
    }

    /// <summary>Every row of the users table, by username. The hash is compared, never shown in a report.</summary>
    public async Task<IReadOnlyList<StoredUser>> GetUsersAsync()
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand(
            "SELECT username, role, password_hash FROM users ORDER BY username;", connection);
        await using var reader = await command.ExecuteReaderAsync();
        var users = new List<StoredUser>();
        while (await reader.ReadAsync())
        {
            users.Add(new StoredUser(reader.GetString(0), reader.GetString(1), reader.GetString(2)));
        }
        return users;
    }

    public async Task<long> CountDailyResultsAsync() =>
        Convert.ToInt64(await ScalarAsync("SELECT COUNT(*) FROM results;"));

    public async Task<IReadOnlyList<StoredCampaign>> GetCampaignsAsync()
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand(
            """
            SELECT c.campaign_name, ch.channel_name, c.start_date, c.end_date, c.roi_goal
              FROM campaigns c
              JOIN channels ch ON ch.channel_id = c.channel_id
             ORDER BY c.campaign_name;
            """,
            connection);
        await using var reader = await command.ExecuteReaderAsync();
        var campaigns = new List<StoredCampaign>();
        while (await reader.ReadAsync())
        {
            campaigns.Add(new StoredCampaign(
                reader.GetString(0),
                reader.GetString(1),
                DateOnly.FromDateTime(reader.GetDateTime(2)),
                DateOnly.FromDateTime(reader.GetDateTime(3)),
                reader.IsDBNull(4) ? null : reader.GetDecimal(4)));
        }
        return campaigns;
    }

    public async Task<IReadOnlyList<StoredDailyResult>> GetDailyResultsAsync(string campaignName)
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand(
            """
            SELECT r.result_date, r.spend, r.impressions, r.clicks, r.leads, r.revenue
              FROM results r
              JOIN campaigns c ON c.campaign_id = r.campaign_id
             WHERE c.campaign_name = @name
             ORDER BY r.result_date;
            """,
            connection);
        command.Parameters.AddWithValue("@name", campaignName);
        await using var reader = await command.ExecuteReaderAsync();
        var results = new List<StoredDailyResult>();
        while (await reader.ReadAsync())
        {
            results.Add(new StoredDailyResult(
                DateOnly.FromDateTime(reader.GetDateTime(0)),
                reader.GetDecimal(1),
                reader.GetInt32(2),
                reader.GetInt32(3),
                reader.GetInt32(4),
                reader.GetDecimal(5)));
        }
        return results;
    }

    private async Task<MySqlConnection> OpenAsync()
    {
        var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }

    private async Task ExecuteAsync(string sql)
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task<object?> ScalarAsync(string sql)
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand(sql, connection);
        return await command.ExecuteScalarAsync();
    }
}

public record StoredCampaign(string Name, string ChannelName, DateOnly StartDate, DateOnly EndDate, decimal? RoiGoal);

public record StoredDailyResult(DateOnly Date, decimal Spend, int Impressions, int Clicks, int Leads, decimal Revenue);

/// <summary>A row of the users table. ToString leaves the hash out, so the report shows only its first characters.</summary>
public record StoredUser(string Username, string Role, string PasswordHash)
{
    public override string ToString() => $"{Username} ({Role}, hash {PasswordHash[..Math.Min(12, PasswordHash.Length)]}…)";
}

[CollectionDefinition(Name)]
public sealed class TestDatabaseCollection : ICollectionFixture<TestDatabase>, ICollectionFixture<VerificationReport>
{
    // Every test shares one database, so the collection also makes them run one at a time.
    public const string Name = "Test database";
}
