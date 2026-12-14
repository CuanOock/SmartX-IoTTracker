using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartX.Api.Services;

namespace SmartX.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PredictiveController(DeviceStateManager stateManager, PredictiveEngine predictiveEngine) : ControllerBase
{
    [HttpPost("log-search")]
    public IActionResult LogSearch([FromBody] string query)
    {
        stateManager.LogSearch(query);
        return Ok();
    }

    [HttpGet("insights")]
    public IActionResult GetInsights()
    {
        var insights = predictiveEngine.GenerateInsights(stateManager);
        return Ok(insights);
    }
}