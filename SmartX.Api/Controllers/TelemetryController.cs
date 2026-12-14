using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartX.Api.Data;
using SmartX.Api.Models;
using SmartX.Api.Models.Telemetry;
using SmartX.Api.Models.Telemetry.DTOs;
using SmartX.Api.Services;

namespace SmartX.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelemetryController(AppDbContext db, DeviceStateManager stateManager) : ControllerBase
{
    [HttpPost("environmental")]
    public async Task<IActionResult> PostEnvironmental([FromBody] TelemetryPacket<EnvironmentalDTO> packet)
    {
        if (packet?.DTO == null) return BadRequest("Invalid packet.");

        var record = new TelemetryRecord
        {
            SensorId = packet.SensorId,
            Timestamp = packet.Timestamp,
            PayloadType = nameof(EnvironmentalDTO),
            PayloadJson = JsonSerializer.Serialize(packet.DTO)
        };

        db.TelemetryRecords.Add(record);
        await db.SaveChangesAsync();

        
        bool isCritical = packet.DTO.SoilMoisture < 25 || packet.DTO.SoilMoisture > 90;
        stateManager.ProcessTelemetry(record, isCritical ? 1 : 0);

        return Accepted();
    }

    [HttpPost("power")]
    public async Task<IActionResult> PostPower([FromBody] TelemetryPacket<PowerDTO> packet)
    {
        if (packet?.DTO == null) return BadRequest("Invalid packet.");
        var record = new TelemetryRecord { SensorId = packet.SensorId, Timestamp = packet.Timestamp, PayloadType = nameof(PowerDTO), PayloadJson = JsonSerializer.Serialize(packet.DTO) };
        db.TelemetryRecords.Add(record);
        await db.SaveChangesAsync();
        stateManager.ProcessTelemetry(record, 0);
        return Accepted();
    }

    [HttpPost("actuator")]
    public async Task<IActionResult> PostActuator([FromBody] TelemetryPacket<ActuatorDTO> packet)
    {
        if (packet?.DTO == null) return BadRequest("Invalid packet.");
        var record = new TelemetryRecord { SensorId = packet.SensorId, Timestamp = packet.Timestamp, PayloadType = nameof(ActuatorDTO), PayloadJson = JsonSerializer.Serialize(packet.DTO) };
        db.TelemetryRecords.Add(record);
        await db.SaveChangesAsync();
        stateManager.ProcessTelemetry(record, 0);
        return Accepted();
    }

    [HttpGet("sensor/{sensorId}")]
    public async Task<IActionResult> GetTelemetryForSensor(Guid sensorId)
    {
        var records = await db.TelemetryRecords.Where(t => t.SensorId == sensorId).OrderByDescending(t => t.Timestamp).ToListAsync();
        return Ok(records);
    }
}