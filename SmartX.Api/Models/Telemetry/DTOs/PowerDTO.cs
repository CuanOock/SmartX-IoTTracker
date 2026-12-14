namespace SmartX.Api.Models.Telemetry.DTOs;

public class PowerDTO
{
    public int Wattage { get; set; }
    public float Voltage { get; set; }
    public float Amperage { get; set; }

    public static PowerDTO operator +(PowerDTO a, PowerDTO b)
    {
        return new PowerDTO
        {
            Wattage = a.Wattage + b.Wattage,
            Voltage = (a.Voltage + b.Voltage) / 2,
            Amperage = a.Amperage + b.Amperage
        };
    }
}