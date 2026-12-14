using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartX.Api.Models;

public class Sensor : INotifyPropertyChanged
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "MAC Address is required.")]
    [RegularExpression(@"^([0-9A-Fa-f]{2}[:-]){5}([0-9A-Fa-f]{2})$", ErrorMessage = "Invalid MAC Address format. Use AA:BB:CC:DD:EE:FF")]
    public string MacAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Deployment Location is required.")]
    [MinLength(5, ErrorMessage = "Deployment Location must be at least 5 characters.")]
    public string DeploymentLocation { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sensor Category is required.")]
    public string Category { get; set; } = string.Empty;

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public List<MediaAttachment> MediaAttachments { get; set; } = new();

    [NotMapped]
    public List<TelemetryRecord> TelemetryHistory { get; set; } = new();

    private bool _isOffline;
    [NotMapped]
    public bool IsOffline
    {
        get => _isOffline;
        set { _isOffline = value; OnPropertyChanged(nameof(IsOffline)); }
    }

    private bool _isAlertActive;
    [NotMapped]
    public bool IsAlertActive
    {
        get => _isAlertActive;
        set { _isAlertActive = value; OnPropertyChanged(nameof(IsAlertActive)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}