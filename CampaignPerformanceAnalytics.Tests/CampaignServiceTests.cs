using System.Globalization;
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

    // The campaign-details spec's Further Notes table: Channel, Spend, Revenue, Leads, Impressions, Clicks, ROI.
    private static readonly Dictionary<string, string[]> SpecTiles = new()
    {
        ["Awareness Banner Display"] = ["Display", "$5,829.42", "$3,898.44", "65", "1,874,633", "3,416", "-33.1%"],
        ["Back to School Social"] = ["Social", "$6,769.47", "$11,664.35", "234", "753,383", "7,410", "72.3%"],
        ["Brand Keywords Search"] = ["Search", "$8,509.33", "$25,259.79", "565", "143,179", "7,958", "196.8%"],
        ["Cart Reminder Email"] = ["Email", "$1,158.94", "$4,006.47", "132", "46,525", "2,051", "245.7%"],
        ["Competitor Keywords Search"] = ["Search", "$9,942.47", "$17,431.79", "233", "141,387", "4,212", "75.3%"],
        ["Fall Newsletter Email"] = ["Email", "$1,716.25", "$3,327.36", "110", "86,001", "2,519", "93.9%"],
        ["Influencer Promo Social"] = ["Social", "$6,980.82", "$5,490.88", "107", "507,112", "4,135", "-21.3%"],
        ["Retargeting Display"] = ["Display", "$4,349.43", "$10,999.23", "184", "1,442,963", "6,181", "152.9%"],
    };

    [Fact]
    public Task Clean_sample_CSV_gives_each_Campaign_its_details_and_tiles() =>
        RunAsync("02", "Clean sample CSV: each of the 8 Campaigns' details line and six tiles", async checks =>
        {
            await ImportSampleAsync("campaign_results_clean.csv");
            var fileTotals = SumCleanFileByCampaign();
            checks.Equal("Campaigns in the file", 8, fileTotals.Count);

            foreach (var item in await GetCampaignListAsync())
            {
                var campaign = await GetFoundDetailsAsync(item.Id);
                var name = campaign.Name;
                var file = fileTotals[name];
                var totals = campaign.Totals;

                checks.Equal($"{name} name", item.Name, name);
                checks.Equal($"{name} start date", September1, campaign.StartDate);
                checks.Equal($"{name} end date", September30, campaign.EndDate);
                checks.Equal($"{name} ROI Goal", "Not set", KpiFormatter.RoiGoal(campaign.RoiGoal));

                // The raw totals, against the file summed in decimal.
                checks.Equal($"{name} spend (file)", file.Spend, totals.TotalSpend);
                checks.Equal($"{name} revenue (file)", file.Revenue, totals.TotalRevenue);
                checks.Equal($"{name} leads (file)", file.Leads, totals.TotalLeads);
                checks.Equal($"{name} impressions (file)", file.Impressions, totals.TotalImpressions);
                checks.Equal($"{name} clicks (file)", file.Clicks, totals.TotalClicks);
                checks.Equal($"{name} ROI (file)", (file.Revenue - file.Spend) / file.Spend, totals.OverallRoi);

                // The strings the page shows, against the spec's table.
                checks.SequenceEqual($"{name} Channel and tiles", SpecTiles[name],
                [
                    ChannelDisplay.Name(campaign.ChannelName),
                    KpiFormatter.Money(totals.TotalSpend),
                    KpiFormatter.Money(totals.TotalRevenue),
                    KpiFormatter.Count(totals.TotalLeads),
                    KpiFormatter.Count(totals.TotalImpressions),
                    KpiFormatter.Count(totals.TotalClicks),
                    KpiFormatter.Roi(totals.OverallRoi),
                ]);
            }
        });

    [Fact]
    public Task A_set_ROI_Goal_is_shown_as_a_percentage() =>
        RunAsync("02", "A Campaign inserted with ROI Goal 0.25 gives the Goal 25.0%", async checks =>
        {
            var id = await database.InsertCampaignAsync("Goal Campaign", "email", September1, September30, roiGoal: 0.25m);

            var campaign = await GetFoundDetailsAsync(id);

            checks.Equal("ROI Goal", 0.25m, campaign.RoiGoal);
            checks.Equal("ROI Goal text", "25.0%", KpiFormatter.RoiGoal(campaign.RoiGoal));
            checks.Equal("Channel text", "Email", ChannelDisplay.Name(campaign.ChannelName));
        });

    [Fact]
    public Task Zero_spend_gives_no_ROI_and_keeps_its_revenue() =>
        RunAsync("02", "A Campaign whose Daily Results all have spend 0 gives ROI N/A and its real revenue", async checks =>
        {
            var id = await database.InsertCampaignAsync("Free Campaign", "social", September1, September30);
            await database.InsertDailyResultAsync(id, new StoredDailyResult(September1, 0m, 1000, 10, 2, 40.50m));
            await database.InsertDailyResultAsync(id, new StoredDailyResult(September30, 0m, 500, 5, 1, 9.25m));

            var totals = (await GetFoundDetailsAsync(id)).Totals;

            checks.Equal("spend", 0m, totals.TotalSpend);
            checks.Equal("ROI", null, totals.OverallRoi);
            checks.Equal("ROI text", "N/A (spend is 0)", KpiFormatter.Roi(totals.OverallRoi));
            // 40.50 + 9.25
            checks.Equal("revenue text", "$49.75", KpiFormatter.Money(totals.TotalRevenue));
        });

    [Fact]
    public Task Each_Campaign_totals_only_its_own_Daily_Results() =>
        RunAsync("02", "Two Campaigns with different figures each total only their own Daily Results", async checks =>
        {
            var first = await database.InsertCampaignAsync("First Campaign", "search", September1, September30);
            var second = await database.InsertCampaignAsync("Second Campaign", "display", September1, September30);
            await database.InsertDailyResultAsync(first, new StoredDailyResult(September1, 100m, 1000, 50, 5, 300m));
            await database.InsertDailyResultAsync(first, new StoredDailyResult(September30, 100m, 2000, 70, 3, 100m));
            await database.InsertDailyResultAsync(second, new StoredDailyResult(September1, 40m, 9000, 9, 1, 30m));

            var firstTotals = (await GetFoundDetailsAsync(first)).Totals;
            var secondTotals = (await GetFoundDetailsAsync(second)).Totals;

            // First: spend 200, revenue 400, ROI (400 − 200) ÷ 200 = 100%.
            checks.SequenceEqual("First Campaign tiles",
                ["$200.00", "$400.00", "8", "3,000", "120", "100.0%"], Tiles(firstTotals));
            // Second: spend 40, revenue 30, ROI (30 − 40) ÷ 40 = −25%.
            checks.SequenceEqual("Second Campaign tiles",
                ["$40.00", "$30.00", "1", "9,000", "9", "-25.0%"], Tiles(secondTotals));
        });

    [Fact]
    public Task Bad_IDs_give_NotFound() =>
        RunAsync("03", "null, 0, -1 and an ID one past the highest Campaign ID each give NotFound", async checks =>
        {
            await database.InsertCampaignAsync("First Campaign", "search", September1, September30);
            await database.InsertCampaignAsync("Second Campaign", "email", September1, September30);
            var onePastHighest = (await GetCampaignListAsync()).Max(c => c.Id) + 1;

            foreach (var id in new int?[] { null, 0, -1, onePastHighest })
            {
                var result = await database.CreateCampaignService().GetCampaignDetailsAsync(id);
                var label = id == onePastHighest ? "one past the highest ID" : IdLabel(id);
                checks.Equal($"{label} status", CampaignDetailsStatus.NotFound, result.Status);
                checks.Equal($"{label} Campaign", (CampaignDetails?)null, result.Campaign);
                checks.Equal($"{label} error message", (string?)null, result.ErrorMessage);
            }
        });

    [Fact]
    public Task A_Campaign_with_no_Daily_Results_is_Found_with_zero_totals() =>
        RunAsync("03", "A Campaign with no Daily Results is Found with $0.00 / 0 tiles and ROI N/A", async checks =>
        {
            var id = await database.InsertCampaignAsync("Empty Campaign", "display", September1, September30);

            var campaign = await GetFoundDetailsAsync(id);
            var totals = campaign.Totals;

            checks.Equal("name", "Empty Campaign", campaign.Name);
            checks.Equal("has Daily Results", false, totals.HasDailyResults);
            checks.Equal("spend", 0m, totals.TotalSpend);
            checks.Equal("revenue", 0m, totals.TotalRevenue);
            checks.Equal("leads", 0L, totals.TotalLeads);
            checks.Equal("impressions", 0L, totals.TotalImpressions);
            checks.Equal("clicks", 0L, totals.TotalClicks);
            checks.Equal("ROI", null, totals.OverallRoi);
            checks.SequenceEqual("tiles", ["$0.00", "$0.00", "0", "0", "0", "N/A (spend is 0)"], Tiles(totals));
        });

    [Fact]
    public Task No_Campaigns_gives_an_empty_list_not_a_failure() =>
        RunAsync("03", "With results and campaigns emptied, the list is a success with no entries", async checks =>
        {
            // InitializeAsync has already emptied results and campaigns.
            var result = await database.CreateCampaignService().GetCampaignListAsync();

            checks.Equal("Failed", false, result.Failed);
            checks.Equal("error message", (string?)null, result.ErrorMessage);
            checks.Equal("entries", 0, result.Campaigns?.Count);
        });

    // ---- helpers ----

    /// <summary>How a requested ID is named in the report: "null" for a missing ID, otherwise the number.</summary>
    internal static string IdLabel(int? id) => id?.ToString(CultureInfo.InvariantCulture) ?? "null";

    /// <summary>The six tile strings, in the page's order: Spend, Revenue, Leads, Impressions, Clicks, ROI.</summary>
    private static string[] Tiles(KpiTotals totals) =>
    [
        KpiFormatter.Money(totals.TotalSpend),
        KpiFormatter.Money(totals.TotalRevenue),
        KpiFormatter.Count(totals.TotalLeads),
        KpiFormatter.Count(totals.TotalImpressions),
        KpiFormatter.Count(totals.TotalClicks),
        KpiFormatter.Roi(totals.OverallRoi),
    ];

    private record FileTotals(decimal Spend, decimal Revenue, long Leads, long Impressions, long Clicks);

    /// <summary>
    /// Sums the clean sample CSV per Campaign straight from the file, in decimal, as an independent
    /// source for the expected totals. The file has no quoted fields, so splitting on commas is enough.
    /// </summary>
    private static Dictionary<string, FileTotals> SumCleanFileByCampaign() =>
        File.ReadLines(RepositoryPaths.SampleData("campaign_results_clean.csv"))
            .Skip(1)
            .Where(line => line.Length > 0)
            .Select(line => line.Split(','))
            // campaign_name,channel,date,spend,impressions,clicks,leads,revenue
            .GroupBy(f => f[0])
            .ToDictionary(g => g.Key, g => new FileTotals(
                Spend: g.Sum(f => decimal.Parse(f[3], CultureInfo.InvariantCulture)),
                Revenue: g.Sum(f => decimal.Parse(f[7], CultureInfo.InvariantCulture)),
                Leads: g.Sum(f => long.Parse(f[6], CultureInfo.InvariantCulture)),
                Impressions: g.Sum(f => long.Parse(f[4], CultureInfo.InvariantCulture)),
                Clicks: g.Sum(f => long.Parse(f[5], CultureInfo.InvariantCulture))));

    /// <summary>Reads one Campaign's details, requiring it to have been found.</summary>
    private async Task<CampaignDetails> GetFoundDetailsAsync(int? id)
    {
        var result = await database.CreateCampaignService().GetCampaignDetailsAsync(id);
        Assert.Equal(CampaignDetailsStatus.Found, result.Status);
        return result.Campaign!;
    }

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

/// <summary>
/// The Campaign pages when the database can't be reached. These tests touch no database at all: there is
/// no table-emptying setup, and the service is pointed at a port where nothing listens. They stay in
/// the "Test database" collection only so that their checks are recorded in the campaign-details report.
/// </summary>
[Collection(TestDatabaseCollection.Name)]
public sealed class CampaignServiceDatabaseFailureTests(VerificationReport report, ITestOutputHelper output)
{
    private const string UnreachableConnectionString =
        "Server=127.0.0.1;Port=1;Database=campaign_analytics_test;User ID=nobody;Password=none;Connection Timeout=2";

    private readonly CampaignService _service = new(UnreachableConnectionString);

    [Fact]
    public Task Unreachable_database_gives_a_failed_list_with_no_entries() =>
        RunAsync("Database can't be reached: the list is Failed with its error message and no entries", async checks =>
        {
            var result = await _service.GetCampaignListAsync();

            checks.Equal("Failed", true, result.Failed);
            checks.Equal("error message",
                "The Campaigns couldn't load because of a database error. Try again later.", result.ErrorMessage);
            checks.Equal("entries", (IReadOnlyList<CampaignListItem>?)null, result.Campaigns);
        });

    [Fact]
    public Task Unreachable_database_gives_failed_details_not_NotFound() =>
        RunAsync("Database can't be reached: a real-looking ID gives Failed, not NotFound or zero tiles", async checks =>
        {
            var result = await _service.GetCampaignDetailsAsync(1);

            checks.Equal("status", CampaignDetailsStatus.Failed, result.Status);
            checks.Equal("error message",
                "The Campaign couldn't load because of a database error. Try again later.", result.ErrorMessage);
            checks.Equal("Campaign", (CampaignDetails?)null, result.Campaign);
        });

    [Fact]
    public Task Null_zero_and_negative_IDs_are_NotFound_without_asking_the_database() =>
        RunAsync("null, 0 and -1 give NotFound even when the database can't be reached, so it is never asked", async checks =>
        {
            foreach (var id in new int?[] { null, 0, -1 })
            {
                var result = await _service.GetCampaignDetailsAsync(id);
                checks.Equal($"{CampaignServiceTests.IdLabel(id)} status", CampaignDetailsStatus.NotFound, result.Status);
            }
        });

    private async Task RunAsync(string title, Func<TestChecks, Task> body)
    {
        var checks = report.StartTest(ReportFeature.CampaignDetails, "03", title, output);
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
}
