namespace SmartX.Api.Models;

public class TelemetryRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SensorId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string PayloadType { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
}