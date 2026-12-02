using CampaignPerformanceAnalytics.Models;
using CampaignPerformanceAnalytics.Services;
using Xunit.Abstractions;

namespace CampaignPerformanceAnalytics.Tests;

/// <summary>
/// Integration tests of CampaignService.SetRoiGoalAsync against campaign_analytics_test. Every test reads
/// roi_goal back, so an invalid entry is proven never to reach the database. Expected results, messages and
/// stored ratios come from the goal-alerts spec's SetRoiGoalAsync table, not from the code.
/// </summary>
[Collection(TestDatabaseCollection.Name)]
public sealed class CampaignServiceSetRoiGoalTests(TestDatabase database, VerificationReport report, ITestOutputHelper output)
    : IAsyncLifetime
{
    private static readonly DateOnly September1 = new(2026, 9, 1);
    private static readonly DateOnly September30 = new(2026, 9, 30);

    // xUnit creates a new instance per test, so this empties the tables before every test.
    public Task InitializeAsync() => database.EmptyResultsAndCampaignsAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public Task Valid_entries_are_saved_as_ratios() =>
        RunAsync("Each valid entry gives Saved and stores the percentage ÷ 100", async checks =>
        {
            // Entered text → roi_goal stored, from the spec's table.
            var rows = new (string Entered, decimal Stored)[]
            {
                ("50", 0.500m), ("50.0", 0.500m), (" 50 ", 0.500m), ("50%", 0.500m),
                ("75.3", 0.753m), ("-10", -0.100m), ("0", 0.000m), ("-0", 0.000m),
                ("-100", -1.000m), ("1000", 10.000m),
            };

            foreach (var (entered, stored) in rows)
            {
                // A fresh Campaign for each entry, so one row can't pass because of the one before.
                var name = $"Campaign [{entered}]";
                var id = await database.InsertCampaignAsync(name, "search", September1, September30);

                var result = await database.CreateCampaignService().SetRoiGoalAsync(id, entered);

                checks.Equal($"[{entered}] status", SetRoiGoalStatus.Saved, result.Status);
                checks.Equal($"[{entered}] message", (string?)null, result.ErrorMessage);
                checks.Equal($"[{entered}] roi_goal after", (decimal?)stored, await StoredGoalAsync(name));
            }
        });

    [Fact]
    public Task A_new_Goal_replaces_the_old_one() =>
        RunAsync("Saving 50 then 30 leaves 0.300", async checks =>
        {
            var id = await database.InsertCampaignAsync("Goal Campaign", "search", September1, September30);
            var service = database.CreateCampaignService();

            checks.Equal("50 status", SetRoiGoalStatus.Saved, (await service.SetRoiGoalAsync(id, "50")).Status);
            checks.Equal("30 status", SetRoiGoalStatus.Saved, (await service.SetRoiGoalAsync(id, "30")).Status);
            checks.Equal("roi_goal after", (decimal?)0.300m, await StoredGoalAsync("Goal Campaign"));
        });

    [Fact]
    public Task Saving_the_same_Goal_again_is_Saved() =>
        RunAsync("Saving 50 twice gives Saved both times, though the second changes no value", async checks =>
        {
            var id = await database.InsertCampaignAsync("Goal Campaign", "search", September1, September30);
            var service = database.CreateCampaignService();

            checks.Equal("first 50 status", SetRoiGoalStatus.Saved, (await service.SetRoiGoalAsync(id, "50")).Status);
            checks.Equal("second 50 status", SetRoiGoalStatus.Saved, (await service.SetRoiGoalAsync(id, "50")).Status);
            checks.Equal("roi_goal after", (decimal?)0.500m, await StoredGoalAsync("Goal Campaign"));
        });

    [Fact]
    public Task Saving_one_Campaigns_Goal_changes_nothing_else() =>
        RunAsync("With two Campaigns, saving one's Goal leaves the other's Goal and both names and dates unchanged",
            async checks =>
            {
                var october1 = new DateOnly(2026, 10, 1);
                var october31 = new DateOnly(2026, 10, 31);
                var target = await database.InsertCampaignAsync("Target Campaign", "search", September1, September30);
                await database.InsertCampaignAsync("Other Campaign", "email", october1, october31, roiGoal: 0.250m);

                var result = await database.CreateCampaignService().SetRoiGoalAsync(target, "75.3");

                checks.Equal("status", SetRoiGoalStatus.Saved, result.Status);
                checks.SequenceEqual("both Campaigns after",
                [
                    new StoredCampaign("Other Campaign", "email", october1, october31, 0.250m),
                    new StoredCampaign("Target Campaign", "search", September1, September30, 0.753m),
                ],
                    await database.GetCampaignsAsync());
            });

    [Fact]
    public Task Bad_IDs_give_NotFound_and_change_no_Campaign() =>
        RunAsync("null, 0, -1 and an ID one past the highest give NotFound for a valid entry, and no Campaign changes",
            async checks =>
            {
                var first = await database.InsertCampaignAsync("First Campaign", "search", September1, September30);
                var second = await database.InsertCampaignAsync("Second Campaign", "email", September1, September30,
                    roiGoal: 0.250m);
                var onePastHighest = Math.Max(first, second) + 1;
                var before = await database.GetCampaignsAsync();

                foreach (var id in new int?[] { null, 0, -1, onePastHighest })
                {
                    var label = id == onePastHighest ? "one past the highest ID" : CampaignServiceTests.IdLabel(id);

                    var result = await database.CreateCampaignService().SetRoiGoalAsync(id, "50");

                    checks.Equal($"{label} status", SetRoiGoalStatus.NotFound, result.Status);
                    checks.Equal($"{label} message", (string?)null, result.ErrorMessage);
                }

                checks.SequenceEqual("Campaigns after", before, await database.GetCampaignsAsync());
            });

    private const string NotANumber = "Enter an ROI goal as a number.";
    private const string TooManyDecimals = "Enter the goal with at most one decimal place.";
    private const string OutOfRange = "Enter a goal between -100 and 1,000.";

    // Entered text → the message, from the spec's table. A 40-digit number is too large for a decimal.
    private static readonly (string? Entered, string Message)[] InvalidEntries =
    [
        ("abc", NotANumber), ("fifty", NotANumber), ("1e3", NotANumber), ("1,000", NotANumber),
        ("50%%", NotANumber), ("+50", NotANumber), (".5", NotANumber), ("50.", NotANumber),
        ("", NotANumber), ("   ", NotANumber), (null, NotANumber),
        ("33.33", TooManyDecimals),
        ("-100.1", OutOfRange), ("1000.1", OutOfRange), ("5000", OutOfRange),
        (new string('9', 40), OutOfRange),
    ];

    [Fact]
    public Task Invalid_entries_give_their_message_and_a_Campaign_with_no_Goal_keeps_none() =>
        RunAsync("Each invalid entry gives Invalid with its message, and a Campaign with no Goal stays NULL",
            checks => CheckInvalidEntriesAsync(checks, startingGoal: null));

    [Fact]
    public Task Invalid_entries_give_their_message_and_keep_an_existing_Goal() =>
        RunAsync("Each invalid entry gives Invalid with its message, and a Campaign with Goal 0.500 keeps it",
            checks => CheckInvalidEntriesAsync(checks, startingGoal: 0.500m));

    private async Task CheckInvalidEntriesAsync(TestChecks checks, decimal? startingGoal)
    {
        var id = await database.InsertCampaignAsync("Goal Campaign", "email", September1, September30, startingGoal);

        foreach (var (entered, message) in InvalidEntries)
        {
            var label = entered is null ? "null" : $"[{entered}]";

            var result = await database.CreateCampaignService().SetRoiGoalAsync(id, entered);

            checks.Equal($"{label} status", SetRoiGoalStatus.Invalid, result.Status);
            checks.Equal($"{label} message", message, result.ErrorMessage);
            checks.Equal($"{label} roi_goal after", startingGoal, await StoredGoalAsync("Goal Campaign"));
        }
    }

    // ---- helpers ----

    private async Task<decimal?> StoredGoalAsync(string campaignName) =>
        (await database.GetCampaignsAsync()).Single(c => c.Name == campaignName).RoiGoal;

    private async Task RunAsync(string title, Func<TestChecks, Task> body)
    {
        var checks = report.StartTest(ReportFeature.GoalAlerts, "03", title, output);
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

/// <summary>
/// Saving a Goal when the database can't be reached. This test touches no database at all: there is no
/// table-emptying setup, and the service is pointed at a port where nothing listens. It stays in the
/// "Test database" collection only so that its checks are recorded in the goal-alerts report.
/// </summary>
[Collection(TestDatabaseCollection.Name)]
public sealed class CampaignServiceSetRoiGoalFailureTests(VerificationReport report, ITestOutputHelper output)
{
    private const string UnreachableConnectionString =
        "Server=127.0.0.1;Port=1;Database=campaign_analytics_test;User ID=nobody;Password=none;Connection Timeout=2";

    [Fact]
    public async Task Unreachable_database_gives_Failed_not_Saved()
    {
        var checks = report.StartTest(ReportFeature.GoalAlerts, "03",
            "Database can't be reached: a valid entry for a real-looking ID gives Failed with its message", output);
        try
        {
            var result = await new CampaignService(UnreachableConnectionString).SetRoiGoalAsync(1, "50");

            checks.Equal("status", SetRoiGoalStatus.Failed, result.Status);
            checks.Equal("message",
                "The ROI goal couldn't be saved because of a database error. Try again later.", result.ErrorMessage);
        }
        catch (Exception ex)
        {
            checks.Stopped(ex);
            throw;
        }
        checks.AssertAll();
    }
}
