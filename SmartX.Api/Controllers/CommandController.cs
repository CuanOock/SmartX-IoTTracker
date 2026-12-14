using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartX.Api.Models;
using SmartX.Api.Services;

namespace SmartX.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class CommandController(DeviceStateManager stateManager) : ControllerBase
{
    [HttpPost("issue")]
    public IActionResult IssueCommand([FromBody] ManualCommand command)
    {
        command.IssuedAt = DateTime.UtcNow;
        stateManager.IssueCommand(command);
        return Ok(command);
    }

    [HttpPost("undo")]
    public IActionResult UndoCommand()
    {
        var undoneCommand = stateManager.UndoLastCommand();
        if (undoneCommand == null) return BadRequest("No commands to undo.");
        return Ok(undoneCommand);
    }

    [HttpPost("power-on/{id}")]
    public IActionResult PowerOn(Guid id)
    {
        stateManager.PowerOn(id);
        return Ok();
    }

    [HttpPost("log-alert/{id}")]
    public IActionResult LogAlert(Guid id)
    {
        stateManager.SetOffline(id);
        return Ok();
    }

    [HttpGet("live-devices")]
    public IActionResult GetLiveDevices() => Ok(stateManager.LiveDevices.Values);

    [HttpGet("alerts")]
    public IActionResult GetActiveAlerts() => Ok(stateManager.GetActiveAlerts());

    [HttpGet("offline")]
    public IActionResult GetOfflineSensors() => Ok(stateManager.GetOfflineSensors());

    [HttpGet("history")]
    public IActionResult GetHistory() => Ok(stateManager.GetHistory());
}