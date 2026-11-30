using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
}
