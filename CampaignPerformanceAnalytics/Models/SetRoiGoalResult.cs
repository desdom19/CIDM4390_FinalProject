namespace CampaignPerformanceAnalytics.Models;

/// <summary>What saving an ROI Goal came to: exactly one of these.</summary>
public enum SetRoiGoalStatus
{
    /// <summary>The Goal was saved, or the Campaign already had exactly that Goal.</summary>
    Saved,

    /// <summary>The entry broke one of the rules; nothing reached the database.</summary>
    Invalid,

    /// <summary>No Campaign has the ID asked for.</summary>
    NotFound,

    /// <summary>The database couldn't be written; never shown as saved.</summary>
    Failed,
}

/// <summary>
/// The result of <c>CampaignService.SetRoiGoalAsync</c>. The message is set only when Invalid (which rule
/// the entry broke) or Failed (the database error message), and is shown next to the form's field.
/// </summary>
public class SetRoiGoalResult
{
    private SetRoiGoalResult(SetRoiGoalStatus status, string? message)
    {
        Status = status;
        ErrorMessage = message;
    }

    public SetRoiGoalStatus Status { get; }

    /// <summary>Set only when <see cref="Status"/> is Invalid or Failed.</summary>
    public string? ErrorMessage { get; }

    public static SetRoiGoalResult Saved() => new(SetRoiGoalStatus.Saved, null);

    public static SetRoiGoalResult Invalid(string message) => new(SetRoiGoalStatus.Invalid, message);

    public static SetRoiGoalResult NotFound() => new(SetRoiGoalStatus.NotFound, null);

    public static SetRoiGoalResult Failure(string message) => new(SetRoiGoalStatus.Failed, message);
}
