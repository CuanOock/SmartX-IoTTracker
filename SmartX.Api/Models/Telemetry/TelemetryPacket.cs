namespace SmartX.Api.Models.Telemetry;

public class TelemetryPacket<T>
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SensorId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public T? DTO { get; set; }
}