using System.Globalization;

namespace CampaignPerformanceAnalytics.Services;

/// <summary>Which of the five Goal Alerts a Campaign shows.</summary>
public enum GoalAlertKind
{
    /// <summary>The ROI is lower than the ROI Goal, as the page shows them; shown in red.</summary>
    BelowGoal,

    /// <summary>The ROI is higher than the ROI Goal, as the page shows them; shown in green.</summary>
    AboveGoal,

    /// <summary>The ROI and the ROI Goal show the same percentage; shown in green.</summary>
    OnTarget,

    /// <summary>The Campaign has no ROI Goal; shown in grey. Wins over Zero spend.</summary>
    NoGoalSet,

    /// <summary>The Campaign has an ROI Goal but its total spend is 0, so it has no ROI; shown in grey.</summary>
    ZeroSpend,
}

/// <summary>
/// A Campaign's Goal Alert: how its ROI compares with its ROI Goal. Pure, with no database, so the
/// Campaign Details page and the tests share the one set of rules.
/// </summary>
/// <param name="Text">What the page shows, e.g. "Above goal by 40.0 points".</param>
public sealed record GoalAlert(GoalAlertKind Kind, string Text)
{
    /// <summary>
    /// Works out the Goal Alert, checking in this order: no Goal → No goal set; no ROI → Zero spend;
    /// otherwise both are rounded to one decimal of a percent and compared, so the gap always equals
    /// the difference between the two numbers on the page.
    /// </summary>
    /// <param name="roiGoal">The Campaign's ROI Goal as a ratio (0.50 is 50%); null when it has none.</param>
    /// <param name="roi">The Campaign's ROI as a ratio, as <c>KpiTotals.OverallRoi</c> gives it; null when total spend is 0.</param>
    public static GoalAlert For(decimal? roiGoal, decimal? roi)
    {
        if (roiGoal is null)
        {
            return new(GoalAlertKind.NoGoalSet, "No goal set");
        }
        if (roi is null)
        {
            return new(GoalAlertKind.ZeroSpend, "Zero spend");
        }

        var gap = RoundedPercent(roi.Value) - RoundedPercent(roiGoal.Value);
        if (gap == 0)
        {
            return new(GoalAlertKind.OnTarget, "On target");
        }

        // The same pattern as KpiFormatter's percentages: commas and one decimal, here with no % sign.
        var points = Math.Abs(gap).ToString("#,##0.0", CultureInfo.InvariantCulture);
        return gap > 0
            ? new(GoalAlertKind.AboveGoal, $"Above goal by {points} points")
            : new(GoalAlertKind.BelowGoal, $"Below goal by {points} points");
    }

    /// <summary>
    /// A ratio as a percentage rounded to one decimal, half away from zero: the rounding KpiFormatter's
    /// "#,##0.0" pattern gives, so 0.4995 is 50.0, as the page shows it. GoalAlertTests guards this.
    /// </summary>
    private static decimal RoundedPercent(decimal ratio) =>
        Math.Round(ratio * 100, 1, MidpointRounding.AwayFromZero);
}
