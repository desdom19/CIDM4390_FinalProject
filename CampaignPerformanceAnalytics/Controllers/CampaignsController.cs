using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CampaignPerformanceAnalytics.Models;
using CampaignPerformanceAnalytics.Services;

namespace CampaignPerformanceAnalytics.Controllers;

// Any logged-in User, Marketer or Admin: no Role is named, so neither can be locked out by accident.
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
        switch (result.Status)
        {
            case CampaignDetailsStatus.Found:
                return View(result.Campaign);

            case CampaignDetailsStatus.NotFound:
                // The not-found page is sent with a 404, so a bad link shows as "not found" in the
                // browser's developer tools. The requested ID isn't passed to the view, so it can't be shown.
                var notFound = View("CampaignNotFound");
                notFound.StatusCode = StatusCodes.Status404NotFound;
                return notFound;

            default:
                // The error message replaces the tiles: a failure is never shown as zeros or as not found.
                return View("CampaignLoadFailed", result.ErrorMessage);
        }
    }
}
