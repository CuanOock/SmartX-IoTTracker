namespace SmartX.Api.Models;

public class PredictiveInsight
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string InsightType { get; set; } = string.Empty;
    public Guid? RelatedSensorId { get; set; }
}