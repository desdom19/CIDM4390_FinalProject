using CampaignPerformanceAnalytics.Models;
using CampaignPerformanceAnalytics.Services;
using Xunit.Abstractions;

namespace CampaignPerformanceAnalytics.Tests;

/// <summary>
/// Integration tests of the Goal Alert that CampaignService.GetCampaignDetailsAsync returns, against
/// campaign_analytics_test. Nothing in the app sets a Goal yet, so Goals go straight into campaigns.
/// Expected text comes from the goal-alerts spec and the clean sample CSV, not from the code.
/// </summary>
[Collection(TestDatabaseCollection.Name)]
public sealed class CampaignServiceGoalAlertTests(TestDatabase database, VerificationReport report, ITestOutputHelper output)
    : IAsyncLifetime
{
    private static readonly DateOnly September1 = new(2026, 9, 1);
    private static readonly DateOnly September30 = new(2026, 9, 30);

    // xUnit creates a new instance per test, so this empties the tables before every test.
    public Task InitializeAsync() => database.EmptyResultsAndCampaignsAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public Task Clean_sample_CSV_with_a_Goal_on_Brand_Keywords_Search() =>
        RunAsync("01", "Clean sample CSV: Brand Keywords Search with Goal 1.500 is Above goal by 46.8 points; a Campaign with no Goal is No goal set",
            async checks =>
            {
                await ImportSampleAsync("campaign_results_clean.csv");
                await database.SetRoiGoalAsync("Brand Keywords Search", 1.500m);

                // ROI 196.8% (from the campaign-details spec) against a Goal of 150.0%.
                var brand = await GetFoundDetailsAsync("Brand Keywords Search");
                checks.Equal("Brand Keywords Search ROI tile", "196.8%", KpiFormatter.Roi(brand.Totals.OverallRoi));
                checks.Equal("Brand Keywords Search ROI Goal", "150.0%", KpiFormatter.RoiGoal(brand.RoiGoal));
                checks.Equal("Brand Keywords Search alert kind", GoalAlertKind.AboveGoal, brand.GoalAlert.Kind);
                checks.Equal("Brand Keywords Search alert text", "Above goal by 46.8 points", brand.GoalAlert.Text);

                var cart = await GetFoundDetailsAsync("Cart Reminder Email");
                checks.Equal("Cart Reminder Email ROI Goal", "Not set", KpiFormatter.RoiGoal(cart.RoiGoal));
                checks.Equal("Cart Reminder Email alert kind", GoalAlertKind.NoGoalSet, cart.GoalAlert.Kind);
                checks.Equal("Cart Reminder Email alert text", "No goal set", cart.GoalAlert.Text);
            });

    [Fact]
    public Task A_Goal_and_no_Daily_Results_is_Zero_spend() =>
        RunAsync("01", "A Campaign with a Goal and no Daily Results is Zero spend", async checks =>
        {
            var id = await database.InsertCampaignAsync("Goal Campaign", "search", September1, September30, roiGoal: 0.500m);

            var alert = (await GetFoundDetailsAsync(id)).GoalAlert;

            checks.Equal("alert kind", GoalAlertKind.ZeroSpend, alert.Kind);
            checks.Equal("alert text", "Zero spend", alert.Text);
        });

    [Fact]
    public Task A_Goal_and_only_zero_spend_Daily_Results_is_Zero_spend() =>
        RunAsync("01", "A Campaign with a Goal whose Daily Results all have spend 0 is Zero spend", async checks =>
        {
            var id = await database.InsertCampaignAsync("Free Campaign", "social", September1, September30, roiGoal: 0.500m);
            await database.InsertDailyResultAsync(id, new StoredDailyResult(September1, 0m, 1000, 10, 2, 40.50m));
            await database.InsertDailyResultAsync(id, new StoredDailyResult(September30, 0m, 500, 5, 1, 9.25m));

            var alert = (await GetFoundDetailsAsync(id)).GoalAlert;

            checks.Equal("alert kind", GoalAlertKind.ZeroSpend, alert.Kind);
            checks.Equal("alert text", "Zero spend", alert.Text);
        });

    [Fact]
    public Task No_Goal_and_no_Daily_Results_is_No_goal_set() =>
        RunAsync("01", "A Campaign with no Goal and no Daily Results is No goal set, not Zero spend", async checks =>
        {
            var id = await database.InsertCampaignAsync("Empty Campaign", "email", September1, September30);

            var alert = (await GetFoundDetailsAsync(id)).GoalAlert;

            checks.Equal("alert kind", GoalAlertKind.NoGoalSet, alert.Kind);
            checks.Equal("alert text", "No goal set", alert.Text);
        });

    // ---- helpers ----

    private async Task<CampaignDetails> GetFoundDetailsAsync(string campaignName)
    {
        var list = await database.CreateCampaignService().GetCampaignListAsync();
        Assert.False(list.Failed, list.ErrorMessage);
        return await GetFoundDetailsAsync(list.Campaigns.Single(c => c.Name == campaignName).Id);
    }

    private async Task<CampaignDetails> GetFoundDetailsAsync(int id)
    {
        var result = await database.CreateCampaignService().GetCampaignDetailsAsync(id);
        Assert.Equal(CampaignDetailsStatus.Found, result.Status);
        return result.Campaign!;
    }

    private async Task ImportSampleAsync(string fileName)
    {
        await using var stream = File.OpenRead(RepositoryPaths.SampleData(fileName));
        var summary = await database.CreateImportService().ImportAsync(stream, fileName);
        Assert.Null(summary.ErrorMessage);
    }

    /// <param name="sourceTicket">The goal-alerts ticket whose behaviour the test covers, e.g. "01".</param>
    private async Task RunAsync(string sourceTicket, string title, Func<TestChecks, Task> body)
    {
        var checks = report.StartTest(ReportFeature.GoalAlerts, sourceTicket, title, output);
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
