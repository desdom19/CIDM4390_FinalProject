namespace CampaignPerformanceAnalytics.Services;

/// <summary>
/// How a Channel's name is shown on every page: the ROI by Channel chart and Campaign Details share
/// this one rule, so the two can never show a Channel differently.
/// </summary>
public static class ChannelDisplay
{
    /// <summary>The stored name with its first letter capitalised, e.g. "email" → "Email".</summary>
    public static string Name(string storedName) =>
        storedName.Length == 0
            ? storedName
            : char.ToUpperInvariant(storedName[0]) + storedName[1..];
}
