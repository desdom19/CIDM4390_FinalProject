using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using CampaignPerformanceAnalytics.Models;
using MySqlConnector;

namespace CampaignPerformanceAnalytics.Services;

/// <summary>
/// Reads the Campaigns, for the Campaign List and Campaign Details pages, and saves a Campaign's ROI Goal,
/// for the Set ROI Goal page, in the campaign_analytics database.
/// </summary>
public partial class CampaignService
{
    // campaign_name uses MySQL's case-insensitive collation, so "Alpha" sorts before "beta".
    // campaign_id breaks a tie, so the order never changes between loads.
    private const string ListQuery =
        """
        SELECT campaign_id, campaign_name, start_date, end_date
          FROM campaigns
         ORDER BY campaign_name, campaign_id;
        """;

    private const string CampaignQuery =
        """
        SELECT c.campaign_name, ch.channel_name, c.start_date, c.end_date, c.roi_goal
          FROM campaigns c
          JOIN channels ch ON ch.channel_id = c.channel_id
         WHERE c.campaign_id = @id;
        """;

    // Only this Campaign's Daily Results. COALESCE turns the NULL that SUM gives over no rows into 0;
    // CAST AS SIGNED reads the count sums back as 64-bit integers, as DashboardService does.
    private const string TotalsQuery =
        """
        SELECT COUNT(*)                                      AS daily_result_count,
               COALESCE(SUM(spend), 0)                       AS total_spend,
               COALESCE(SUM(revenue), 0)                     AS total_revenue,
               CAST(COALESCE(SUM(leads), 0) AS SIGNED)       AS total_leads,
               CAST(COALESCE(SUM(impressions), 0) AS SIGNED) AS total_impressions,
               CAST(COALESCE(SUM(clicks), 0) AS SIGNED)      AS total_clicks
          FROM results
         WHERE campaign_id = @id;
        """;

    private const string UpdateGoalQuery =
        "UPDATE campaigns SET roi_goal = @roiGoal WHERE campaign_id = @id;";

    // The Goal limits, as percentages. roi_goal is DECIMAL(7,3), so 1,000% (10.000) fits.
    private const decimal MinimumGoalPercentage = -100m;
    private const decimal MaximumGoalPercentage = 1000m;

    private const string NotANumberMessage = "Enter an ROI goal as a number.";
    private const string TooManyDecimalsMessage = "Enter the goal with at most one decimal place.";
    private const string OutOfRangeMessage = "Enter a goal between -100 and 1,000.";

    private const string ListFailureMessage =
        "The Campaigns couldn't load because of a database error. Try again later.";

    private const string DetailsFailureMessage =
        "The Campaign couldn't load because of a database error. Try again later.";

    private const string SaveGoalFailureMessage =
        "The ROI goal couldn't be saved because of a database error. Try again later.";

    private readonly string _connectionString;
    private readonly ILogger<CampaignService>? _logger;

    public CampaignService(string connectionString, ILogger<CampaignService>? logger = null)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    /// <summary>
    /// Every Campaign's ID, name and dates, A→Z by name. A database error gives a failed result,
    /// never an empty list.
    /// </summary>
    public async Task<CampaignListResult> GetCampaignListAsync()
    {
        try
        {
            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new MySqlCommand(ListQuery, connection);
            await using var reader = await command.ExecuteReaderAsync();

            var campaigns = new List<CampaignListItem>();
            while (await reader.ReadAsync())
            {
                campaigns.Add(new CampaignListItem(
                    Id: reader.GetInt32(0),
                    Name: reader.GetString(1),
                    StartDate: DateOnly.FromDateTime(reader.GetDateTime(2)),
                    EndDate: DateOnly.FromDateTime(reader.GetDateTime(3))));
            }
            return CampaignListResult.Success(campaigns);
        }
        catch (MySqlException ex)
        {
            _logger?.LogError(ex, "The Campaign List couldn't be read.");
            return CampaignListResult.Failure(ListFailureMessage);
        }
    }

    /// <summary>
    /// One Campaign and its totals over its own Daily Results, read in one read-only REPEATABLE READ
    /// transaction on one connection, so the heading, details line and tiles come from the same
    /// snapshot of the data. A missing, zero or negative ID is NotFound without asking the database.
    /// A database error gives Failed, never zero totals or NotFound.
    /// </summary>
    public async Task<CampaignDetailsResult> GetCampaignDetailsAsync(int? id)
    {
        if (id is not > 0)
        {
            return CampaignDetailsResult.NotFound();
        }

        try
        {
            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, isReadOnly: true);

            var result = await ReadCampaignAsync(connection, transaction, id.Value);

            await transaction.CommitAsync();
            return result;
        }
        catch (MySqlException ex)
        {
            _logger?.LogError(ex, "The details of Campaign {CampaignId} couldn't be read.", id);
            return CampaignDetailsResult.Failure(DetailsFailureMessage);
        }
    }

    /// <summary>
    /// Checks a Goal an Admin typed as a percentage and saves it as that Campaign's ROI Goal, as a ratio
    /// (50 → 0.500). A missing, zero or negative ID is NotFound without asking the database; an invalid
    /// entry is Invalid with its message and never reaches the database. Only this Campaign's roi_goal
    /// changes. A database error gives Failed, never Saved.
    /// </summary>
    public async Task<SetRoiGoalResult> SetRoiGoalAsync(int? id, string? enteredGoal)
    {
        if (id is not > 0)
        {
            return SetRoiGoalResult.NotFound();
        }

        if (!TryReadGoal(enteredGoal, out var ratio, out var invalidMessage))
        {
            return SetRoiGoalResult.Invalid(invalidMessage);
        }

        try
        {
            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new MySqlCommand(UpdateGoalQuery, connection);
            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@roiGoal", ratio);
            // MySqlConnector counts the rows the WHERE found, not the rows whose value changed, so saving
            // the Goal a Campaign already has still counts 1. Only a missing Campaign counts 0.
            var found = await command.ExecuteNonQueryAsync();
            return found == 0 ? SetRoiGoalResult.NotFound() : SetRoiGoalResult.Saved();
        }
        catch (MySqlException ex)
        {
            _logger?.LogError(ex, "The ROI Goal of Campaign {CampaignId} couldn't be saved.", id);
            return SetRoiGoalResult.Failure(SaveGoalFailureMessage);
        }
    }

    /// <summary>
    /// Checks an entered Goal (a percentage) by the spec's rules, in order, and gives the ratio to save.
    /// Every entry, however long or odd, gives a ratio or a message, never an exception.
    /// </summary>
    private static bool TryReadGoal(
        string? enteredGoal, out decimal ratio, [NotNullWhen(false)] out string? invalidMessage)
    {
        ratio = 0m;

        // 1. Spaces at both ends are ignored, and one trailing % is allowed ("50%" means 50).
        var text = (enteredGoal ?? "").Trim(' ');
        if (text.EndsWith('%'))
        {
            text = text[..^1];
        }

        // 2. An optional -, digits, and optionally . and digits: no +, exponent, commas or bare point.
        if (!GoalPattern().IsMatch(text))
        {
            invalidMessage = NotANumberMessage;
            return false;
        }

        // 3. At most one decimal place, so what's saved is exactly what the page shows.
        var point = text.IndexOf('.');
        if (point >= 0 && text.Length - point - 1 > 1)
        {
            invalidMessage = TooManyDecimalsMessage;
            return false;
        }

        // 4. A number too large for a decimal is out of range too.
        if (!decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var percentage)
            || percentage < MinimumGoalPercentage || percentage > MaximumGoalPercentage)
        {
            invalidMessage = OutOfRangeMessage;
            return false;
        }

        // 5. Worked out in decimal, so 75.3 saves as exactly 0.753.
        ratio = percentage / 100m;
        invalidMessage = null;
        return true;
    }

    // [0-9], not \d, which would also match other scripts' digits; \z, not $, which allows a final newline.
    [GeneratedRegex("^-?[0-9]+(\\.[0-9]+)?\\z", RegexOptions.CultureInvariant)]
    private static partial Regex GoalPattern();

    private static async Task<CampaignDetailsResult> ReadCampaignAsync(
        MySqlConnection connection, MySqlTransaction transaction, int id)
    {
        string name, channelName;
        DateOnly startDate, endDate;
        decimal? roiGoal;

        await using (var command = new MySqlCommand(CampaignQuery, connection, transaction))
        {
            command.Parameters.AddWithValue("@id", id);
            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return CampaignDetailsResult.NotFound();
            }
            name = reader.GetString(0);
            channelName = reader.GetString(1);
            startDate = DateOnly.FromDateTime(reader.GetDateTime(2));
            endDate = DateOnly.FromDateTime(reader.GetDateTime(3));
            roiGoal = reader.IsDBNull(4) ? null : reader.GetDecimal(4);
        }

        var totals = await ReadTotalsAsync(connection, transaction, id);
        return CampaignDetailsResult.Found(new CampaignDetails(id, name, channelName, startDate, endDate, roiGoal, totals));
    }

    /// <summary>Sums spend, revenue, leads, impressions and clicks over only this Campaign's Daily Results.</summary>
    private static async Task<KpiTotals> ReadTotalsAsync(MySqlConnection connection, MySqlTransaction transaction, int id)
    {
        await using var command = new MySqlCommand(TotalsQuery, connection, transaction);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();

        return new KpiTotals(
            HasDailyResults: reader.GetInt64(0) > 0,
            TotalSpend: reader.GetDecimal(1),
            TotalRevenue: reader.GetDecimal(2),
            TotalLeads: reader.GetInt64(3),
            TotalImpressions: reader.GetInt64(4),
            TotalClicks: reader.GetInt64(5));
    }
}
