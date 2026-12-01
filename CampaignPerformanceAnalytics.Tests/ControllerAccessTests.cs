using System.Reflection;
using CampaignPerformanceAnalytics.Controllers;
using CampaignPerformanceAnalytics.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit.Abstractions;

namespace CampaignPerformanceAnalytics.Tests;

/// <summary>
/// Which pages need a logged-in User, and which Role, read from the [Authorize] and [AllowAnonymous]
/// attributes on the controllers and their actions. No HTTP calls are made and no database is used; the
/// tests stay in the "Test database" collection only so that their checks are recorded in the
/// login-logout, role-page-restrictions and goal-alerts reports.
/// </summary>
[Collection(TestDatabaseCollection.Name)]
public sealed class ControllerAccessTests(VerificationReport report, ITestOutputHelper output)
{
    [Fact]
    public void Dashboard_and_Import_need_a_logged_in_User_and_the_login_page_does_not()
    {
        var checks = report.StartTest(ReportFeature.LogInLogOut, "01",
            "Dashboard and Import actions need a logged-in User; the Account login actions allow anyone", output);
        try
        {
            foreach (var controller in new[] { typeof(DashboardController), typeof(ImportController) })
            {
                foreach (var action in Actions(controller))
                {
                    checks.Equal($"{Describe(controller, action)} needs a logged-in User", true, NeedsLoggedInUser(controller, action));
                }
            }

            var loginActions = Actions(typeof(AccountController)).Where(a => a.Name == nameof(AccountController.Login)).ToList();
            // GET shows the form and POST submits it: both must exist and both must be open.
            checks.Equal("Account login actions (GET and POST)", 2, loginActions.Count);
            foreach (var action in loginActions)
            {
                checks.Equal($"{Describe(typeof(AccountController), action)} needs a logged-in User", false,
                    NeedsLoggedInUser(typeof(AccountController), action));
            }
        }
        catch (Exception ex)
        {
            checks.Stopped(ex);
            throw;
        }
        checks.AssertAll();
    }

    [Fact]
    public void Every_Import_action_needs_the_Admin_Role()
    {
        var checks = report.StartTest(ReportFeature.RolePageRestrictions, "02",
            "Every Import action, GET and POST, needs the Admin Role", output);
        try
        {
            var actions = Actions(typeof(ImportController)).ToList();
            // The page and the import submit: both must exist so neither escapes the check below.
            checks.SequenceEqual("Import action verbs", ["GET", "POST"], actions.Select(Verb).Order(StringComparer.Ordinal));
            foreach (var action in actions)
            {
                var name = Describe(typeof(ImportController), action);
                checks.Equal($"{name} needs a logged-in User", true, NeedsLoggedInUser(typeof(ImportController), action));
                checks.SequenceEqual($"{name} needs Roles", ["admin"], RolesNeeded(typeof(ImportController), action));
            }
        }
        catch (Exception ex)
        {
            checks.Stopped(ex);
            throw;
        }
        checks.AssertAll();
    }

    [Fact]
    public void The_Role_on_the_Import_controller_is_the_stored_Admin_value()
    {
        var checks = report.StartTest(ReportFeature.RolePageRestrictions, "02",
            "The Role named on the Import controller is the stored value for Role.Admin, casing included", output);
        try
        {
            var named = typeof(ImportController).GetCustomAttributes(inherit: true).OfType<IAuthorizeData>()
                .Select(a => a.Roles).ToList();
            // Ordinal comparison: "Admin" is a different Role from the stored "admin".
            checks.SequenceEqual("Roles named on the Import controller", [Role.Admin.ToValue()], named);
        }
        catch (Exception ex)
        {
            checks.Stopped(ex);
            throw;
        }
        checks.AssertAll();
    }

    [Fact]
    public void Every_Dashboard_action_needs_a_logged_in_User_and_no_Role()
    {
        var checks = report.StartTest(ReportFeature.RolePageRestrictions, "02",
            "Every Dashboard action needs a logged-in User and no particular Role", output);
        try
        {
            var actions = Actions(typeof(DashboardController)).ToList();
            checks.Equal("Dashboard has at least one action", true, actions.Count > 0);
            foreach (var action in actions)
            {
                var name = Describe(typeof(DashboardController), action);
                checks.Equal($"{name} needs a logged-in User", true, NeedsLoggedInUser(typeof(DashboardController), action));
                checks.SequenceEqual($"{name} needs Roles", [], RolesNeeded(typeof(DashboardController), action));
                // A policy could name a Role too, so none may be set.
                checks.SequenceEqual($"{name} needs policies", [], PoliciesNeeded(typeof(DashboardController), action));
            }
        }
        catch (Exception ex)
        {
            checks.Stopped(ex);
            throw;
        }
        checks.AssertAll();
    }

    [Fact]
    public void Campaign_List_and_Campaign_Details_need_a_logged_in_User_and_no_Role()
    {
        var checks = report.StartTest(ReportFeature.GoalAlerts, "02",
            "Campaigns Index and Details need a logged-in User, and no Role and no policy", output);
        try
        {
            var actions = Actions(typeof(CampaignsController))
                .Where(a => a.Name is nameof(CampaignsController.Index) or nameof(CampaignsController.Details)).ToList();
            checks.SequenceEqual("Campaigns Index and Details actions",
                ["Details GET", "Index GET"], actions.Select(a => $"{a.Name} {Verb(a)}").Order(StringComparer.Ordinal));
            foreach (var action in actions)
            {
                var name = Describe(typeof(CampaignsController), action);
                checks.Equal($"{name} needs a logged-in User", true, NeedsLoggedInUser(typeof(CampaignsController), action));
                checks.SequenceEqual($"{name} needs Roles", [], RolesNeeded(typeof(CampaignsController), action));
                // A policy could name a Role too, so none may be set.
                checks.SequenceEqual($"{name} needs policies", [], PoliciesNeeded(typeof(CampaignsController), action));
            }
        }
        catch (Exception ex)
        {
            checks.Stopped(ex);
            throw;
        }
        checks.AssertAll();
    }

    [Fact]
    public void Every_Set_ROI_Goal_action_needs_a_logged_in_User_and_the_Admin_Role()
    {
        var checks = report.StartTest(ReportFeature.GoalAlerts, "03",
            "Campaigns SetRoiGoal is exactly a GET and a POST, each needing a logged-in User and exactly the stored Admin Role value",
            output);
        try
        {
            var actions = Actions(typeof(CampaignsController))
                .Where(a => a.Name == nameof(CampaignsController.SetRoiGoal)).ToList();
            // The page and the save: both must exist so neither escapes the checks below.
            checks.SequenceEqual("SetRoiGoal action verbs", ["GET", "POST"], actions.Select(Verb).Order(StringComparer.Ordinal));
            foreach (var action in actions)
            {
                var name = Describe(typeof(CampaignsController), action);
                checks.Equal($"{name} needs a logged-in User", true, NeedsLoggedInUser(typeof(CampaignsController), action));
                // Ordinal comparison: "Admin" is a different Role from the stored "admin".
                checks.SequenceEqual($"{name} needs Roles", [Role.Admin.ToValue()], RolesNeeded(typeof(CampaignsController), action));
                checks.SequenceEqual($"{name} needs policies", [], PoliciesNeeded(typeof(CampaignsController), action));
            }

            // Every action is either open to any logged-in User or Admin-only: none escapes both tests.
            var others = Actions(typeof(CampaignsController))
                .Where(a => a.Name is not (nameof(CampaignsController.Index) or nameof(CampaignsController.Details)
                    or nameof(CampaignsController.SetRoiGoal)))
                .Select(a => Describe(typeof(CampaignsController), a));
            checks.SequenceEqual("Campaigns actions covered by neither access test", [], others);
        }
        catch (Exception ex)
        {
            checks.Stopped(ex);
            throw;
        }
        checks.AssertAll();
    }

    [Fact]
    public void The_Access_Denied_action_does_not_need_a_logged_in_User()
    {
        var checks = report.StartTest(ReportFeature.RolePageRestrictions, "02",
            "The Access Denied action does not need a logged-in User", output);
        try
        {
            var actions = Actions(typeof(AccountController)).Where(a => a.Name == nameof(AccountController.AccessDenied)).ToList();
            checks.SequenceEqual("Account Access Denied action verbs", ["GET"], actions.Select(Verb));
            foreach (var action in actions)
            {
                checks.Equal($"{Describe(typeof(AccountController), action)} needs a logged-in User", false,
                    NeedsLoggedInUser(typeof(AccountController), action));
            }
        }
        catch (Exception ex)
        {
            checks.Stopped(ex);
            throw;
        }
        checks.AssertAll();
    }

    /// <summary>
    /// Every Role named by an [Authorize] on the action or its controller, sorted. Empty when no Role is
    /// needed. Each attribute's Roles text is listed whole, so "admin,marketer" or a second attribute shows up.
    /// </summary>
    private static IEnumerable<string> RolesNeeded(Type controller, MethodInfo action) =>
        controller.GetCustomAttributes(inherit: true).Concat(action.GetCustomAttributes(inherit: true))
            .OfType<IAuthorizeData>()
            .Select(a => a.Roles)
            .Where(r => !string.IsNullOrEmpty(r))
            .Select(r => r!)
            .Order(StringComparer.Ordinal)
            .ToList();

    /// <summary>Every policy named by an [Authorize] on the action or its controller, sorted.</summary>
    private static IEnumerable<string> PoliciesNeeded(Type controller, MethodInfo action) =>
        controller.GetCustomAttributes(inherit: true).Concat(action.GetCustomAttributes(inherit: true))
            .OfType<IAuthorizeData>()
            .Select(a => a.Policy)
            .Where(p => !string.IsNullOrEmpty(p))
            .Select(p => p!)
            .Order(StringComparer.Ordinal)
            .ToList();

    private static string Verb(MethodInfo action) => action.GetCustomAttribute<HttpPostAttribute>() is not null ? "POST" : "GET";

    /// <summary>The controller's public action methods, as MVC finds them.</summary>
    private static IEnumerable<MethodInfo> Actions(Type controller) =>
        controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName && m.GetCustomAttribute<NonActionAttribute>() is null);

    /// <summary>
    /// An action needs a logged-in User when it or its controller carries [Authorize] and neither
    /// carries [AllowAnonymous], which always wins.
    /// </summary>
    private static bool NeedsLoggedInUser(Type controller, MethodInfo action)
    {
        bool Has<T>() => controller.GetCustomAttributes(inherit: true).OfType<T>().Any()
                         || action.GetCustomAttributes(inherit: true).OfType<T>().Any();
        return Has<IAuthorizeData>() && !Has<IAllowAnonymous>();
    }

    private static string Describe(Type controller, MethodInfo action)
    {
        var verb = action.GetCustomAttribute<HttpPostAttribute>() is not null ? "POST" : "GET";
        return $"{controller.Name.Replace("Controller", "")}/{action.Name} {verb}";
    }
}
