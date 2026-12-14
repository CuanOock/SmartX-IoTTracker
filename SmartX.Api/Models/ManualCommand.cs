using System;

namespace SmartX.Api.Models;

public class ManualCommand
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SensorId { get; set; }
    public string CommandType { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    public bool IsUndone { get; set; } = false;
}