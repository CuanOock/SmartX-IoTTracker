using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SmartX.Api.Models;

namespace SmartX.Api.Data;

public class DbSeeder
{
    private readonly AppDbContext _db;

    public DbSeeder(AppDbContext db)
    {
        _db = db;
    }

    public async Task SeedAsync()
    {
        await _db.Database.EnsureDeletedAsync();
        await _db.Database.EnsureCreatedAsync();

        var sensor1 = new Sensor
        {
            MacAddress = "00:1B:44:11:3A:B7",
            DeploymentLocation = "Sub-Zone B -> Zone 1 -> Facility A",
            Category = "Environmental"
        };

        var sensor2 = new Sensor
        {
            MacAddress = "00:1B:44:11:3A:C2",
            DeploymentLocation = "Zone 2 -> Facility B",
            Category = "Power Consumption"
        };

        var sensor3 = new Sensor
        {
            MacAddress = "00:1B:44:11:3A:D9",
            DeploymentLocation = "Zone 3 -> Facility A",
            Category = "Actuator"
        };

        _db.Sensors.AddRange(sensor1, sensor2, sensor3);
        await _db.SaveChangesAsync();

        var records = new List<TelemetryRecord>
        {
            new TelemetryRecord
            {
                SensorId = sensor1.Id,
                Timestamp = DateTime.UtcNow.AddMinutes(-2),
                PayloadType = "EnvironmentalDTO",
                PayloadJson = "{\"SoilMoisture\": 45.2, \"Temperature\": 22.1, \"Humidity\": 60.5}"
            },
            new TelemetryRecord
            {
                SensorId = sensor1.Id,
                Timestamp = DateTime.UtcNow.AddMinutes(-5),
                PayloadType = "EnvironmentalDTO",
                PayloadJson = "{\"SoilMoisture\": 44.8, \"Temperature\": 22.3, \"Humidity\": 60.1}"
            },
            new TelemetryRecord
            {
                SensorId = sensor2.Id,
                Timestamp = DateTime.UtcNow.AddMinutes(-1),
                PayloadType = "PowerDTO",
                PayloadJson = "{\"Wattage\": 1500, \"Voltage\": 220.5, \"Amperage\": 6.8}"
            },
            new TelemetryRecord
            {
                SensorId = sensor2.Id,
                Timestamp = DateTime.UtcNow.AddMinutes(-6),
                PayloadType = "PowerDTO",
                PayloadJson = "{\"Wattage\": 1520, \"Voltage\": 221.0, \"Amperage\": 6.9}"
            },
            new TelemetryRecord
            {
                SensorId = sensor3.Id,
                Timestamp = DateTime.UtcNow.AddMinutes(-3),
                PayloadType = "ActuatorDTO",
                PayloadJson = "{\"ValveState\": true, \"MotorSpeedRpm\": 1200}"
            },
            new TelemetryRecord
            {
                SensorId = sensor3.Id,
                Timestamp = DateTime.UtcNow.AddMinutes(-15),
                PayloadType = "ActuatorDTO",
                PayloadJson = "{\"ValveState\": false, \"MotorSpeedRpm\": 0}"
            }
        };

        _db.TelemetryRecords.AddRange(records);
        await _db.SaveChangesAsync();
    }
}