namespace CampaignPerformanceAnalytics.Models;

/// <summary>What the Set ROI Goal page shows: the Campaign the Goal is for, and the text in the ROI goal field.</summary>
/// <param name="Campaign">The Campaign, read the same way as for its Campaign Details page.</param>
/// <param name="EnteredGoal">The field's text: the current Goal as a percentage to one decimal, or empty.</param>
public record SetRoiGoalPage(CampaignDetails Campaign, string EnteredGoal);
