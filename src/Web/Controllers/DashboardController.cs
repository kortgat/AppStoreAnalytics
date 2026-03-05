using AppStoreAnalytics.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppStoreAnalytics.Web.Controllers;

public class DashboardController(IDashboardService dashboardService) : Controller
{
    public async Task<IActionResult> Index(int appId = 1, int days = 30)
    {
        var model = await dashboardService.GetDashboardAsync(appId, days);
        ViewBag.AppId = appId;
        ViewBag.Days = days;
        return View(model);
    }

    public async Task<IActionResult> Reviews(int appId = 1, int page = 1)
    {
        var reviews = await dashboardService.GetReviewsAsync(appId, page);
        ViewBag.AppId = appId;
        ViewBag.Page = page;
        return View(reviews);
    }

    public async Task<IActionResult> Countries(int appId = 1, int days = 30)
    {
        var model = await dashboardService.GetDashboardAsync(appId, days);
        ViewBag.AppId = appId;
        return View(model.CountryBreakdowns);
    }

    public async Task<IActionResult> Compare(int appId = 1, int days = 30)
    {
        var model = await dashboardService.GetDashboardAsync(appId, days);
        ViewBag.AppId = appId;
        return View(model);
    }
}
