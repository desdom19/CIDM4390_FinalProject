using CampaignPerformanceAnalytics.Models;
using CampaignPerformanceAnalytics.Services;
using Xunit.Abstractions;

namespace CampaignPerformanceAnalytics.Tests;

/// <summary>
/// Integration tests through the CampaignService seam, against campaign_analytics_test.
/// Expected names, order and dates come from the campaign-details spec and the clean sample CSV, not from the code.
/// </summary>
[Collection(TestDatabaseCollection.Name)]
public sealed class CampaignServiceTests(TestDatabase database, VerificationReport report, ITestOutputHelper output)
    : IAsyncLifetime
{
    private static readonly DateOnly September1 = new(2026, 9, 1);
    private static readonly DateOnly September30 = new(2026, 9, 30);

    // xUnit creates a new instance per test, so this empties the tables before every test.
    public Task InitializeAsync() => database.EmptyResultsAndCampaignsAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public Task Clean_sample_CSV_lists_the_8_Campaigns_A_to_Z_with_their_dates() =>
        RunAsync("01", "Clean sample CSV: the 8 Campaigns A→Z, each dated Sep 1 to Sep 30, 2026", async checks =>
        {
            await ImportSampleAsync("campaign_results_clean.csv");

            var campaigns = await GetCampaignListAsync();

            checks.SequenceEqual("names, in order",
                [
                    "Awareness Banner Display", "Back to School Social", "Brand Keywords Search", "Cart Reminder Email",
                    "Competitor Keywords Search", "Fall Newsletter Email", "Influencer Promo Social", "Retargeting Display",
                ],
                campaigns.Select(c => c.Name));
            foreach (var campaign in campaigns)
            {
                checks.Equal($"{campaign.Name} start date", September1, campaign.StartDate);
                checks.Equal($"{campaign.Name} end date", September30, campaign.EndDate);
                checks.Equal($"{campaign.Name} date range text", "Sep 1, 2026 – Sep 30, 2026",
                    KpiFormatter.DateRange(campaign.StartDate, campaign.EndDate));
            }
            // Each "View details" button links to its own Campaign, so no two may share an ID.
            checks.Equal("distinct IDs", 8, campaigns.Select(c => c.Id).Distinct().Count());
        });

    [Fact]
    public Task Campaigns_are_sorted_by_name_ignoring_letter_case() =>
        RunAsync("01", "Campaigns inserted out of order and in mixed case come back A→Z, case ignored", async checks =>
        {
            foreach (var name in new[] { "beta", "charlie", "Alpha" })
            {
                await database.InsertCampaignAsync(name, "search", September1, September30);
            }

            var campaigns = await GetCampaignListAsync();

            checks.SequenceEqual("names, in order", ["Alpha", "beta", "charlie"], campaigns.Select(c => c.Name));
        });

    // ---- helpers ----

    /// <summary>
    /// Runs one test's body with its own set of recorded checks, then fails the test if any check
    /// didn't match. An exception is recorded in the report before it fails the test.
    /// </summary>
    /// <param name="sourceTicket">The campaign-details ticket whose behaviour the test covers, e.g. "01".</param>
    private async Task RunAsync(string sourceTicket, string title, Func<TestChecks, Task> body)
    {
        var checks = report.StartTest(ReportFeature.CampaignDetails, sourceTicket, title, output);
        try
        {
            await body(checks);
        }
        catch (Exception ex)
        {
            checks.Stopped(ex);
            throw;
        }
        checks.AssertAll();
    }

    /// <summary>Reads the Campaign List, requiring the read to have succeeded.</summary>
    private async Task<IReadOnlyList<CampaignListItem>> GetCampaignListAsync()
    {
        var result = await database.CreateCampaignService().GetCampaignListAsync();
        Assert.False(result.Failed, result.ErrorMessage);
        return result.Campaigns;
    }

    private async Task ImportSampleAsync(string fileName)
    {
        await using var stream = File.OpenRead(RepositoryPaths.SampleData(fileName));
        var summary = await database.CreateImportService().ImportAsync(stream, fileName);
        // The list only means something if the file was imported.
        Assert.Null(summary.ErrorMessage);
    }
}
