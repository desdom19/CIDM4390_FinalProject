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
        // Ticket 03 adds the not-found view and the database-failure message; until then a bare 404
        // and a 500 stand in, so neither can be mistaken for a Campaign.
        return result.Status switch
        {
            CampaignDetailsStatus.Found => View(result.Campaign),
            CampaignDetailsStatus.NotFound => NotFound(),
            _ => StatusCode(StatusCodes.Status500InternalServerError),
        };
    }
}
