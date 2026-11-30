using System.Diagnostics.CodeAnalysis;

namespace CampaignPerformanceAnalytics.Models;

/// <summary>
/// What the Campaign List shows: either every Campaign, sorted by name, or an error message when they
/// couldn't be read. Never both, so a failure can't be shown as an empty list. No Campaigns is a success.
/// </summary>
public class CampaignListResult
{
    private CampaignListResult(IReadOnlyList<CampaignListItem>? campaigns, string? errorMessage)
    {
        Campaigns = campaigns;
        ErrorMessage = errorMessage;
    }

    /// <summary>Every Campaign, A→Z by name, letter case ignored; null when <see cref="Failed"/>.</summary>
    public IReadOnlyList<CampaignListItem>? Campaigns { get; }

    /// <summary>Set when the Campaigns couldn't be read; shown in place of the list.</summary>
    public string? ErrorMessage { get; }

    [MemberNotNullWhen(false, nameof(Campaigns))]
    [MemberNotNullWhen(true, nameof(ErrorMessage))]
    public bool Failed => ErrorMessage is not null;

    public static CampaignListResult Success(IReadOnlyList<CampaignListItem> campaigns) => new(campaigns, null);

    public static CampaignListResult Failure(string errorMessage) => new(null, errorMessage);
}

/// <summary>One Campaign on the Campaign List: its ID (for its details address), name and dates.</summary>
public record CampaignListItem(int Id, string Name, DateOnly StartDate, DateOnly EndDate);
