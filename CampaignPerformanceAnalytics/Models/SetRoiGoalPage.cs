namespace CampaignPerformanceAnalytics.Models;

/// <summary>What the Set ROI Goal page shows: the Campaign the Goal is for, the text in the ROI goal field, and any error.</summary>
/// <param name="Campaign">The Campaign, read the same way as for its Campaign Details page.</param>
/// <param name="EnteredGoal">The field's text: the current Goal as a percentage to one decimal, or empty, or what the Admin typed.</param>
/// <param name="ErrorMessage">Why the Goal wasn't saved, shown next to the field; null when the form is first shown.</param>
public record SetRoiGoalPage(CampaignDetails Campaign, string EnteredGoal, string? ErrorMessage = null);
