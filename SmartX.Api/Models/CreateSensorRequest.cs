using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SmartX.Api.Models;

public class CreateSensorRequest
{
    [Required]
    [RegularExpression(@"^([0-9A-Fa-f]{2}[:-]){5}([0-9A-Fa-f]{2})$", ErrorMessage = "Invalid MAC Address format.")]
    public string MacAddress { get; set; } = string.Empty;

    [Required]
    [MinLength(5)]
    public string DeploymentLocation { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    public IFormFile? File { get; set; }
}