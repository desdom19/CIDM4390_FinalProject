using System.Globalization;
using CampaignPerformanceAnalytics.Services;
using Xunit.Abstractions;

namespace CampaignPerformanceAnalytics.Tests;

/// <summary>
/// Pure unit tests of the Goal Alert rules; they touch no database. They sit in the "Test database"
/// collection only to share its VerificationReport. Every row comes from the goal-alerts spec's
/// Goal Alert test table, with the Goal and ROI as ratios (0.50 is 50%).
/// </summary>
[Collection(TestDatabaseCollection.Name)]
public sealed class GoalAlertTests(VerificationReport report, ITestOutputHelper output)
{
    // A decimal can't be test data in an attribute, so ratios are written as invariant-culture text;
    // null stands for no ROI Goal, or for no ROI (total spend is 0).
    public static readonly TheoryData<string?, string?, GoalAlertKind, string> SpecTable = new()
    {
        { "0.50", "0.90", GoalAlertKind.AboveGoal, "Above goal by 40.0 points" },
        { "0.50", "0.30", GoalAlertKind.BelowGoal, "Below goal by 20.0 points" },
        { "0.50", "0.50", GoalAlertKind.OnTarget, "On target" },
        { "0.50", "0.5004", GoalAlertKind.OnTarget, "On target" },                  // 50.0 vs 50.0
        { "0.50", "0.4996", GoalAlertKind.OnTarget, "On target" },                  // 50.0 vs 50.0
        { "0.50", "0.5005", GoalAlertKind.AboveGoal, "Above goal by 0.1 points" },  // 50.05 rounds up to 50.1
        { "0.50", "0.4995", GoalAlertKind.OnTarget, "On target" },                  // 49.95 rounds away from zero to 50.0
        { "0.50", "0.4994", GoalAlertKind.BelowGoal, "Below goal by 0.1 points" },  // 49.94 rounds to 49.9
        { null, "0.90", GoalAlertKind.NoGoalSet, "No goal set" },
        { null, null, GoalAlertKind.NoGoalSet, "No goal set" },                     // no Goal is checked before zero spend
        { "0.50", null, GoalAlertKind.ZeroSpend, "Zero spend" },
        { "-0.10", "-0.331", GoalAlertKind.BelowGoal, "Below goal by 23.1 points" },
        { "0", "-0.213", GoalAlertKind.BelowGoal, "Below goal by 21.3 points" },
        { "-0.10", "0.05", GoalAlertKind.AboveGoal, "Above goal by 15.0 points" },
        { "0", "0", GoalAlertKind.OnTarget, "On target" },
        { "0", "12.995", GoalAlertKind.AboveGoal, "Above goal by 1,299.5 points" },
        { "10.00", "-1.00", GoalAlertKind.BelowGoal, "Below goal by 1,100.0 points" },
    };

    /// <summary>The Goal and ROI columns of <see cref="SpecTable"/>: every row with both values present.</summary>
    public static TheoryData<string, string> SpecTableComparedRows()
    {
        var rows = new TheoryData<string, string>();
        foreach (var row in SpecTable)
        {
            if (row[0] is string goal && row[1] is string roi)
            {
                rows.Add(goal, roi);
            }
        }
        return rows;
    }

    [Theory]
    [MemberData(nameof(SpecTable))]
    public void Goal_Alert_follows_the_spec_table(string? goal, string? roi, GoalAlertKind expectedKind, string expectedText) =>
        Run("01", $"Goal Alert: Goal {goal ?? "null"}, ROI {roi ?? "null"}", checks =>
        {
            var alert = GoalAlert.For(Ratio(goal), Ratio(roi));

            checks.Equal("kind", expectedKind, alert.Kind);
            checks.Equal("text", expectedText, alert.Text);
        });

    /// <summary>
    /// The gap the alert states must always equal the difference between the two numbers on the page:
    /// the ROI tile and the ROI Goal in the details line, as KpiFormatter shows them. Rows with no Goal or
    /// no ROI compare nothing and state no gap, so the test above covers them.
    /// </summary>
    [Theory]
    [MemberData(nameof(SpecTableComparedRows))]
    public void Goal_Alert_gap_equals_the_difference_KpiFormatter_shows(string goal, string roi) =>
        Run("01", $"Goal Alert agrees with KpiFormatter: Goal {goal}, ROI {roi}", checks =>
        {
            var alert = GoalAlert.For(Ratio(goal), Ratio(roi));

            var roiTile = KpiFormatter.Roi(Ratio(roi));
            var goalInDetailsLine = KpiFormatter.RoiGoal(Ratio(goal));
            checks.Equal($"gap in \"{alert.Text}\" = ROI tile {roiTile} − ROI Goal {goalInDetailsLine}",
                ShownNumber(roiTile) - ShownNumber(goalInDetailsLine), SignedGap(alert));
        });

    /// <param name="sourceTicket">The goal-alerts ticket whose behaviour the test covers, e.g. "01".</param>
    private void Run(string sourceTicket, string title, Action<TestChecks> body)
    {
        var checks = report.StartTest(ReportFeature.GoalAlerts, sourceTicket, title, output);
        try
        {
            body(checks);
        }
        catch (Exception ex)
        {
            checks.Stopped(ex);
            throw;
        }
        checks.AssertAll();
    }

    private static decimal? Ratio(string? text) =>
        text is null ? null : decimal.Parse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);

    /// <summary>The number in a percentage KpiFormatter shows, e.g. "1,299.5%" → 1299.5.</summary>
    private static decimal ShownNumber(string percentText) =>
        decimal.Parse(percentText.TrimEnd('%'), NumberStyles.Number, CultureInfo.InvariantCulture);

    /// <summary>
    /// The gap the alert's text states, signed: "Above goal by 1,299.5 points" → 1299.5,
    /// "Below goal by 0.1 points" → -0.1, "On target" → 0.
    /// </summary>
    private static decimal SignedGap(GoalAlert alert)
    {
        if (alert.Kind == GoalAlertKind.OnTarget)
        {
            return 0m;
        }
        var points = decimal.Parse(alert.Text.Split(' ')[3], NumberStyles.Number, CultureInfo.InvariantCulture);
        return alert.Kind == GoalAlertKind.AboveGoal ? points : -points;
    }
}
