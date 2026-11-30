using CampaignPerformanceAnalytics.Models;
using MySqlConnector;

namespace CampaignPerformanceAnalytics.Services;

/// <summary>
/// Reads the Campaigns, for the Campaign List and Campaign Details pages, from the campaign_analytics database.
/// </summary>
public class CampaignService
{
    // campaign_name uses MySQL's case-insensitive collation, so "Alpha" sorts before "beta".
    // campaign_id breaks a tie, so the order never changes between loads.
    private const string ListQuery =
        """
        SELECT campaign_id, campaign_name, start_date, end_date
          FROM campaigns
         ORDER BY campaign_name, campaign_id;
        """;

    private const string ListFailureMessage =
        "The Campaigns couldn't load because of a database error. Try again later.";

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
}
