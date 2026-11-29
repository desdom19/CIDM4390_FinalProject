namespace CampaignPerformanceAnalytics.Models;

/// <summary>What kind of User someone is.</summary>
public enum Role
{
    Marketer,
    Admin,
}

/// <summary>
/// The one mapping between a Role and its text, "marketer" or "admin": the value in the users
/// table's role column, and the role kept in a logged-in User's cookie.
/// </summary>
public static class RoleValues
{
    /// <summary>The text for <see cref="Role.Marketer"/>.</summary>
    public const string Marketer = "marketer";

    /// <summary>
    /// The text for <see cref="Role.Admin"/>. A constant so it can name the Role on an [Authorize] attribute,
    /// which can't call <see cref="ToValue"/>.
    /// </summary>
    public const string Admin = "admin";

    public static string ToValue(this Role role) => role switch
    {
        Role.Marketer => Marketer,
        Role.Admin => Admin,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
    };

    public static Role Parse(string value) => value switch
    {
        Marketer => Role.Marketer,
        Admin => Role.Admin,
        _ => throw new InvalidOperationException($"Unknown role '{value}'."),
    };
}
