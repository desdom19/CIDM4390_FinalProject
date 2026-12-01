using System.Diagnostics.CodeAnalysis;
using CampaignPerformanceAnalytics.Services;

namespace CampaignPerformanceAnalytics.Models;

/// <summary>What reading one Campaign's details came to: exactly one of these.</summary>
public enum CampaignDetailsStatus
{
    /// <summary>The Campaign exists: its details and totals were read.</summary>
    Found,

    /// <summary>No Campaign has the ID asked for.</summary>
    NotFound,

    /// <summary>The database couldn't be read; never shown as zero tiles or as not found.</summary>
    Failed,
}

/// <summary>
/// What the Campaign Details page shows: a found Campaign, a Campaign that doesn't exist, or an error
/// message. The Campaign is set only when Found and the message only when Failed.
/// </summary>
public class CampaignDetailsResult
{
    private CampaignDetailsResult(CampaignDetailsStatus status, CampaignDetails? campaign, string? errorMessage)
    {
        Status = status;
        Campaign = campaign;
        ErrorMessage = errorMessage;
    }

    public CampaignDetailsStatus Status { get; }

    /// <summary>The Campaign and its totals; null unless <see cref="IsFound"/>.</summary>
    public CampaignDetails? Campaign { get; }

    /// <summary>Set only when <see cref="Status"/> is Failed; shown in place of the tiles.</summary>
    public string? ErrorMessage { get; }

    [MemberNotNullWhen(true, nameof(Campaign))]
    public bool IsFound => Status == CampaignDetailsStatus.Found;

    public static CampaignDetailsResult Found(CampaignDetails campaign) => new(CampaignDetailsStatus.Found, campaign, null);

    public static CampaignDetailsResult NotFound() => new(CampaignDetailsStatus.NotFound, null, null);

    public static CampaignDetailsResult Failure(string errorMessage) => new(CampaignDetailsStatus.Failed, null, errorMessage);
}

/// <summary>
/// One Campaign as its Campaign Details page shows it, read from one snapshot of the data.
/// </summary>
/// <param name="ChannelName">The Channel's name as stored, e.g. "search"; shown through <c>ChannelDisplay.Name</c>.</param>
/// <param name="RoiGoal">The Campaign's ROI Goal as a fraction (0.25 is 25%); null when it has none.</param>
/// <param name="Totals">Spend, revenue, leads, impressions and clicks summed over only this Campaign's Daily Results.</param>
public record CampaignDetails(
    int Id,
    string Name,
    string ChannelName,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal? RoiGoal,
    KpiTotals Totals)
{
    /// <summary>
    /// The Campaign's Goal Alert, worked out from its ROI Goal and its ROI, the same values as the
    /// details line and the ROI tile, so the three can never disagree.
    /// </summary>
    public GoalAlert GoalAlert => GoalAlert.For(RoiGoal, Totals.OverallRoi);
}
