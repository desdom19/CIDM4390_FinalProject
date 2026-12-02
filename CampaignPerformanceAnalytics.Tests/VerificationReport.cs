using System.Globalization;
using System.Text;
using Xunit.Abstractions;

namespace CampaignPerformanceAnalytics.Tests;

/// <summary>
/// The feature a test belongs to: its .scratch folder, where its verification report is written,
/// and the lines that open that report.
/// </summary>
/// <param name="Folder">The folder under .scratch/, e.g. "csv-import".</param>
/// <param name="Subject">Completes the report heading "Verification report: ...".</param>
/// <param name="Database">The report's "Database:" line: which database the tests use and how.</param>
/// <param name="Seam">The report's "Seam:" line: the interface the tests go through.</param>
public sealed record ReportFeature(string Folder, string Subject, string Database, string Seam)
{
    public static readonly ReportFeature CsvImport = new(
        "csv-import",
        "automated CSV import tests",
        $"`{TestDatabase.RequiredDatabaseName}` (results and campaigns emptied before each test; Channels untouched)",
        "`CsvImportService.ImportAsync`. Each test feeds a CSV stream and checks the returned `ImportSummary` and the rows in the database.");

    public static readonly ReportFeature DashboardKpiTiles = new(
        "dashboard-kpi-tiles",
        "automated dashboard KPI tile tests",
        $"`{TestDatabase.RequiredDatabaseName}` for the `DashboardService` tests (results and campaigns emptied before each test; Channels untouched); "
        + "the `KpiFormatter` tests use no database",
        "`DashboardService.GetDashboardAsync`, whose totals are also passed through `KpiFormatter`, and `KpiFormatter` on its own.");

    public static readonly ReportFeature RoiByChannelBarChart = new(
        "roi-by-channel-bar-chart",
        "automated ROI by Channel bar chart tests",
        $"`{TestDatabase.RequiredDatabaseName}` for the `DashboardService` tests (results and campaigns emptied before each test; Channels untouched); "
        + "the `RoiChart` tests use no database",
        "`DashboardService.GetDashboardAsync`, whose Channel totals are also passed through `RoiChart`, and `RoiChart` on its own.");

    public static readonly ReportFeature LogInLogOut = new(
        "login-logout",
        "automated log in and log out tests",
        $"`{TestDatabase.RequiredDatabaseName}` for the `UserService` tests (users emptied before each test; made-up passwords only, "
        + "never the real seed secrets); the controller attribute tests use no database",
        "`UserService.SeedAsync` and `UserService.LogInAsync`, and the `[Authorize]` / `[AllowAnonymous]` attributes on the controllers.");

    public static readonly ReportFeature RolePageRestrictions = new(
        "role-page-restrictions",
        "automated Role page restriction tests",
        "none: the controller attribute tests make no HTTP calls and use no database",
        "the `[Authorize]` (with its Roles) and `[AllowAnonymous]` attributes on the controllers and their actions, read by reflection.");

    public static readonly ReportFeature CampaignDetails = new(
        "campaign-details",
        "automated Campaign List and Campaign Details tests",
        $"`{TestDatabase.RequiredDatabaseName}` for the `CampaignService` tests (results and campaigns emptied before each test; Channels untouched); "
        + "the `KpiFormatter` and controller attribute tests use no database",
        "`CampaignService.GetCampaignListAsync` and `CampaignService.GetCampaignDetailsAsync`, whose dates, ROI Goals and totals "
        + "are also passed through `KpiFormatter` and Channels through `ChannelDisplay`, `KpiFormatter` on its own, "
        + "and the `[Authorize]` attributes on the Campaigns controller and its actions, read by reflection.");

    public static readonly ReportFeature GoalAlerts = new(
        "goal-alerts",
        "automated Goal Alert tests",
        $"`{TestDatabase.RequiredDatabaseName}` for the `CampaignService` tests (results and campaigns emptied before each test; Channels untouched; "
        + "ROI Goals inserted straight into campaigns); the `GoalAlert` tests use no database",
        "`GoalAlert.For` on its own, checked against `KpiFormatter`, and the Goal Alert that `CampaignService.GetCampaignDetailsAsync` returns.");
}

/// <summary>
/// Collects actual-against-expected figures from every test and, when the run ends, saves one
/// verification report per feature, at .scratch/&lt;feature folder&gt;/verification-report-tests.md.
/// </summary>
/// <remarks>Tests in the "Test database" collection run one at a time, so no locking is needed.</remarks>
public sealed class VerificationReport : IDisposable
{
    private readonly List<(ReportFeature Feature, TestChecks Test)> _tests = [];

    public TestChecks StartTest(ReportFeature feature, string sourceTicket, string title, ITestOutputHelper output)
    {
        var test = new TestChecks(sourceTicket, title, output);
        _tests.Add((feature, test));
        return test;
    }

    public void Dispose()
    {
        // A feature none of whose tests ran (e.g. a filtered run) keeps its previous report.
        foreach (var group in _tests.GroupBy(t => t.Feature, t => t.Test))
        {
            var path = Path.Combine(RepositoryPaths.Root, ".scratch", group.Key.Folder, "verification-report-tests.md");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, Render(group.Key, group.ToList()));
        }
    }

    private static string Render(ReportFeature feature, IReadOnlyList<TestChecks> tests)
    {
        var checks = tests.SelectMany(t => t.Checks).ToList();
        var failedTests = tests.Count(t => !t.Passed);

        var report = new StringBuilder();
        report.AppendLine($"# Verification report: {feature.Subject}");
        report.AppendLine();
        report.AppendLine($"- Run: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}");
        report.AppendLine($"- Database: {feature.Database}");
        report.AppendLine($"- Seam: {feature.Seam}");
        report.AppendLine($"- Tests: {tests.Count - failedTests} of {tests.Count} passed");
        report.AppendLine($"- Checks: {checks.Count(c => c.Passed)} of {checks.Count} matched");
        report.AppendLine();
        report.AppendLine("Generated by the test run; do not edit by hand.");

        // xUnit runs tests in random order; list them by the ticket each comes from, then title.
        foreach (var test in tests.OrderBy(t => t.SourceTicket, StringComparer.Ordinal).ThenBy(t => t.Title, StringComparer.Ordinal))
        {
            report.AppendLine();
            report.AppendLine($"## {test.Title} (from {test.SourceTicket}): {(test.Passed ? "PASS" : "FAIL")}");
            report.AppendLine();
            report.AppendLine("| Check | Expected | Actual | Result |");
            report.AppendLine("|---|---|---|---|");
            foreach (var check in test.Checks)
            {
                report.AppendLine(
                    $"| {Cell(check.Label)} | {Cell(check.Expected)} | {Cell(check.Actual)} | {(check.Passed ? "match" : "**MISMATCH**")} |");
            }
            if (test.Error is not null)
            {
                report.AppendLine();
                report.AppendLine($"Stopped early: {Cell(test.Error)}");
            }
        }
        return report.ToString();

        static string Cell(string text) => text.Replace("|", "\\|").ReplaceLineEndings(" ");
    }
}

/// <summary>
/// The checks of one test. Every check is recorded, matched or not, so the report shows all
/// the actual figures; <see cref="AssertAll"/> then fails the test if any check didn't match.
/// </summary>
/// <param name="sourceTicket">The ticket, in the test's feature folder, whose behaviour the test covers, e.g. "03".</param>
public sealed class TestChecks(string sourceTicket, string title, ITestOutputHelper output)
{
    public record Check(string Label, string Expected, string Actual, bool Passed);

    private readonly List<Check> _checks = [];

    public string SourceTicket { get; } = sourceTicket;
    public string Title { get; } = title;
    public IReadOnlyList<Check> Checks => _checks;
    public string? Error { get; private set; }
    public bool Passed => Error is null && _checks.All(c => c.Passed);

    public void Equal<T>(string label, T expected, T actual) =>
        Record(label, Format(expected), Format(actual), EqualityComparer<T>.Default.Equals(expected, actual));

    /// <summary>Compares two sequences item by item, in order.</summary>
    public void SequenceEqual<T>(string label, IEnumerable<T> expected, IEnumerable<T> actual) =>
        Record(label, Format(expected), Format(actual), expected.SequenceEqual(actual));

    /// <summary>Checks that <paramref name="actual"/> contains every expected fragment, ignoring case.</summary>
    public void Contains(string label, string? actual, params string[] expectedFragments) =>
        Record(label,
            "contains " + string.Join(" and ", expectedFragments.Select(f => $"\"{f}\"")),
            actual is null ? "NULL" : $"\"{actual}\"",
            actual is not null && expectedFragments.All(f => actual.Contains(f, StringComparison.OrdinalIgnoreCase)));

    /// <summary>Records an exception that stopped the test before its checks finished.</summary>
    public void Stopped(Exception exception) => Error = $"{exception.GetType().Name}: {exception.Message}";

    public void AssertAll()
    {
        var mismatches = _checks.Where(c => !c.Passed).ToList();
        Assert.True(mismatches.Count == 0,
            "Mismatched checks:" + Environment.NewLine
            + string.Join(Environment.NewLine, mismatches.Select(c => $"  {c.Label}: expected {c.Expected}, actual {c.Actual}")));
    }

    private void Record(string label, string expected, string actual, bool passed)
    {
        _checks.Add(new Check(label, expected, actual, passed));
        output.WriteLine($"{(passed ? "match   " : "MISMATCH")}  {label}: expected {expected}, actual {actual}");
    }

    // Every value is written culture-independently, so dates always read yyyy-MM-dd.
    private static string Format<T>(T value) => value switch
    {
        null => "NULL",
        DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        StoredDailyResult r =>
            $"{Format(r.Date)}: spend {Format(r.Spend)}, impressions {r.Impressions}, clicks {r.Clicks}, "
            + $"leads {r.Leads}, revenue {Format(r.Revenue)}",
        string text => text,
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        System.Collections.IEnumerable items => "[" + string.Join(", ", items.Cast<object?>().Select(Format)) + "]",
        _ => value.ToString() ?? "",
    };
}
