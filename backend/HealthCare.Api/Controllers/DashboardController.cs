using HealthCare.Application.DTOs;
using HealthCare.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "FrontDesk,Admin")]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _dashboardService;

    public DashboardController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("frontdesk")]
    public async Task<ActionResult<FrontDeskDashboardDto>> GetFrontDeskDashboard()
    {
        var data = await _dashboardService.GetFrontDeskDashboardAsync();
        return Ok(data);
    }
}
