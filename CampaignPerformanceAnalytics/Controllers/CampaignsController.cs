using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CampaignPerformanceAnalytics.Models;
using CampaignPerformanceAnalytics.Services;

namespace CampaignPerformanceAnalytics.Controllers;

// Any logged-in User, Marketer or Admin: no Role is named, so neither can be locked out by accident.
// The Set ROI Goal actions add the Admin Role on top of this.
[Authorize]
// no-store, so pressing Back after logging out can't show a saved copy of the page.
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CampaignsController : Controller
{
    private readonly CampaignService _campaignService;

    public CampaignsController(CampaignService campaignService)
    {
        _campaignService = campaignService;
    }

    /// <summary>The Campaign List.</summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await _campaignService.GetCampaignListAsync());
    }

    /// <summary>
    /// One Campaign's Campaign Details page, at /Campaigns/Details/{id}. The ID is an int?, so a missing
    /// or non-numeric ID binds as null; the service decides what a bad ID means.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        var result = await _campaignService.GetCampaignDetailsAsync(id);
        return result.IsFound ? View(result.Campaign) : NotFoundOrLoadFailed(result);
    }

    /// <summary>
    /// One Campaign's Set ROI Goal page, at /Campaigns/SetRoiGoal/{id}, with the field starting at the
    /// current Goal. Only an Admin: a logged-in Marketer gets the Access Denied page, a logged-out visitor
    /// the login page. A bad ID or a database failure shows the same pages as Campaign Details.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = RoleValues.Admin)]
    public async Task<IActionResult> SetRoiGoal(int? id)
    {
        var result = await _campaignService.GetCampaignDetailsAsync(id);
        return result.IsFound
            ? View(new SetRoiGoalPage(result.Campaign, KpiFormatter.RoiGoalEntry(result.Campaign.RoiGoal)))
            : NotFoundOrLoadFailed(result);
    }

    /// <summary>
    /// Saves the Goal typed on the Set ROI Goal page. Only an Admin, so a Marketer can't save a Goal by a
    /// hand-made POST either. Saved redirects to Campaign Details, so refreshing it never sends the form
    /// again. Invalid and Failed show the form again with the typed text and the message.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = RoleValues.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRoiGoal(int? id, string? roiGoal)
    {
        var saved = await _campaignService.SetRoiGoalAsync(id, roiGoal);
        switch (saved.Status)
        {
            case SetRoiGoalStatus.Saved:
                // Shown once on the Details page, then gone.
                TempData[RoiGoalSavedKey] = "ROI goal saved.";
                return RedirectToAction(nameof(Details), new { id });

            case SetRoiGoalStatus.NotFound:
                return NotFoundOrLoadFailed(CampaignDetailsResult.NotFound());

            default:
                // Invalid or Failed: read the Campaign again so its name and details show above the message.
                // A blank entry binds as null, so it is shown as an empty field.
                var result = await _campaignService.GetCampaignDetailsAsync(id);
                return result.IsFound
                    ? View(new SetRoiGoalPage(result.Campaign, roiGoal ?? "", saved.ErrorMessage))
                    : NotFoundOrLoadFailed(result);
        }
    }

    /// <summary>The TempData key holding the one-time "ROI goal saved." message for Campaign Details.</summary>
    public const string RoiGoalSavedKey = "RoiGoalSaved";

    /// <summary>The page for a Campaign that wasn't found, or whose details couldn't be read.</summary>
    private ViewResult NotFoundOrLoadFailed(CampaignDetailsResult result)
    {
        if (result.Status == CampaignDetailsStatus.NotFound)
        {
            // The not-found page is sent with a 404, so a bad link shows as "not found" in the
            // browser's developer tools. The requested ID isn't passed to the view, so it can't be shown.
            var notFound = View("CampaignNotFound");
            notFound.StatusCode = StatusCodes.Status404NotFound;
            return notFound;
        }

        // The error message replaces the page: a failure is never shown as zeros or as not found.
        return View("CampaignLoadFailed", result.ErrorMessage);
    }
}
