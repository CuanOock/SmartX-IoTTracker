using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartX.Api.Data;
using SmartX.Api.Models;
using SmartX.Api.Services;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;

namespace SmartX.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SensorsController(AppDbContext db, DeviceStateManager stateManager) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> RegisterSensor([FromForm] CreateSensorRequest request)
    {
        var sensor = new Sensor
        {
            MacAddress = request.MacAddress,
            DeploymentLocation = request.DeploymentLocation,
            Category = request.Category
        };

        if (request.File != null && request.File.Length > 0)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + request.File.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.File.CopyToAsync(stream);
            }

            sensor.MediaAttachments.Add(new MediaAttachment
            {
                FileName = request.File.FileName,
                FilePath = $"/uploads/{uniqueFileName}",
                ContentType = request.File.ContentType,
                FileSize = request.File.Length
            });
        }

        db.Sensors.Add(sensor);
        await db.SaveChangesAsync();

        
        stateManager.RegisterDevice(sensor);

        return CreatedAtAction(nameof(GetSensor), new { id = sensor.Id }, sensor);
    }

    [HttpPost("bulk-upload")]
    public async Task<IActionResult> BulkUpload(IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("File is empty.");

        var newSensors = new List<Sensor>();

        using var reader = new StreamReader(file.OpenReadStream());
        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
        {
            var parts = line.Split(',');
            if (parts.Length >= 3)
            {
                newSensors.Add(new Sensor
                {
                    MacAddress = parts[0].Trim(),
                    DeploymentLocation = parts[1].Trim(),
                    Category = parts[2].Trim()
                });
            }
        }

        if (newSensors.Any())
        {
            db.Sensors.AddRange(newSensors);
            await db.SaveChangesAsync();

            foreach (var sensor in newSensors)
            {
                
                stateManager.RegisterDevice(sensor);
            }
        }

        return Ok(new { Count = newSensors.Count });
    }

    [HttpGet]
    public async Task<IActionResult> GetSensors()
    {
        var sensors = await db.Sensors.Include(s => s.MediaAttachments).ToListAsync();
        return Ok(sensors);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSensor(Guid id)
    {
        var sensor = await db.Sensors.Include(s => s.MediaAttachments).FirstOrDefaultAsync(s => s.Id == id);
        if (sensor == null) return NotFound();
        return Ok(sensor);
    }
}