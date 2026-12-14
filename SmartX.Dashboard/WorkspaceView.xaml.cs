using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using SmartX.Api.Models;
using SmartX.Dashboard.Services;

namespace SmartX.Dashboard;

public partial class WorkspaceView : UserControl, INotifyPropertyChanged
{
    private AddSensorWindow? _addSensorWindow;
    private readonly ApiService _apiService;
    private readonly DispatcherTimer _pollingTimer;

    public ObservableCollection<Sensor> Sensors { get; set; } = new();
    public ICollectionView SensorsView { get; set; }

    private PointCollection _graphPoints = new();
    public PointCollection GraphPoints
    {
        get => _graphPoints;
        set { _graphPoints = value; OnPropertyChanged(nameof(GraphPoints)); }
    }

    private string _filterText = string.Empty;
    public string FilterText
    {
        get => _filterText;
        set
        {
            _filterText = value;
            OnPropertyChanged(nameof(FilterText));
            SensorsView.Refresh();
        }
    }

    private Sensor? _selectedSensor;
    public Sensor? SelectedSensor
    {
        get => _selectedSensor;
        set
        {
            _selectedSensor = value;
            OnPropertyChanged(nameof(SelectedSensor));
            if (_selectedSensor != null)
            {
                LoadTelemetryForSensor(_selectedSensor);
            }
            else
            {
                GraphPoints.Clear();
            }
        }
    }

    public WorkspaceView()
    {
        InitializeComponent();
        _apiService = new ApiService();
        DataContext = this;

        SensorsView = CollectionViewSource.GetDefaultView(Sensors);
        SensorsView.Filter = FilterSensors;

        LoadSensors();

        _pollingTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        _pollingTimer.Tick += (s, e) =>
        {
            RefreshStatus();
            if (SelectedSensor != null)
            {
                LoadTelemetryForSensor(SelectedSensor);
            }
        };
        _pollingTimer.Start();
    }

    private void BackToMainMenu_Click(object sender, RoutedEventArgs e)
    {
        _pollingTimer.Stop();
        NavigationService.NavigateToDashboard();
    }

    private void AddSensor_Click(object sender, RoutedEventArgs e)
    {
        if (_addSensorWindow == null)
        {
            _addSensorWindow = new AddSensorWindow();
            _addSensorWindow.SensorSaved += () => LoadSensors();
        }

        if (_addSensorWindow.IsVisible)
        {
            _addSensorWindow.Activate();
        }
        else
        {
            _addSensorWindow.Show();
        }
    }

    private async void BulkUpload_Click(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Select a Bulk Device File",
            Filter = "Text Files (*.txt)|*.txt"
        };

        if (openFileDialog.ShowDialog() == true)
        {
            try
            {
                int count = await _apiService.BulkUploadSensorsAsync(openFileDialog.FileName);
                MessageBox.Show($"Successfully uploaded {count} devices!", "Upload Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadSensors();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to upload devices: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private bool FilterSensors(object obj)
    {
        if (obj is not Sensor sensor) return false;
        if (string.IsNullOrWhiteSpace(FilterText)) return true;

        return sensor.MacAddress.Contains(FilterText, StringComparison.OrdinalIgnoreCase) ||
               sensor.DeploymentLocation.Contains(FilterText, StringComparison.OrdinalIgnoreCase) ||
               sensor.Category.Contains(FilterText, StringComparison.OrdinalIgnoreCase);
    }

    private async void LoadSensors()
    {
        try
        {
            var selectedId = SelectedSensor?.Id;
            var sensors = await _apiService.GetSensorsAsync();
            var offline = await _apiService.GetOfflineSensorsAsync();

            Sensors.Clear();
            foreach (var sensor in sensors)
            {
                sensor.IsOffline = offline.Contains(sensor.Id);
                Sensors.Add(sensor);
            }

            if (selectedId.HasValue)
            {
                SelectedSensor = Sensors.FirstOrDefault(s => s.Id == selectedId.Value);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load sensors: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void RefreshStatus()
    {
        try
        {
            var offline = await _apiService.GetOfflineSensorsAsync();
            foreach (var sensor in Sensors)
            {
                sensor.IsOffline = offline.Contains(sensor.Id);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to update offline status: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void LoadTelemetryForSensor(Sensor sensor)
    {
        try
        {
            var allLiveTelemetry = await _apiService.GetHistoryAsync();

            
            var sensorTelemetry = allLiveTelemetry
                .Where(t => t.SensorId == sensor.Id)
                .OrderByDescending(t => t.Timestamp)
                .ToList();

            sensor.TelemetryHistory = sensorTelemetry;
            OnPropertyChanged(nameof(SelectedSensor));

            UpdateGraph(sensorTelemetry);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load telemetry: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void UpdateGraph(IEnumerable<TelemetryRecord> telemetry)
    {
        var points = new PointCollection();
        var relevantData = telemetry.OrderBy(t => t.Timestamp).TakeLast(20).ToList();

        int index = 0;
        foreach (var record in relevantData)
        {
            try
            {
                using var doc = JsonDocument.Parse(record.PayloadJson);
                double yValue = 0;
                bool foundValue = false;

                if (doc.RootElement.TryGetProperty("value", out var val) || doc.RootElement.TryGetProperty("Value", out val))
                {
                    yValue = val.GetDouble();
                    foundValue = true;
                }
                else if (doc.RootElement.TryGetProperty("SoilMoisture", out var moisture))
                {
                    yValue = moisture.GetDouble();
                    foundValue = true;
                }
                else if (doc.RootElement.TryGetProperty("Wattage", out var wattage))
                {
                    yValue = wattage.GetDouble();
                    foundValue = true;
                }

                if (foundValue)
                {
                    double xPos = index * 30;
                    double yPos = 180 - yValue;
                    yPos = Math.Clamp(yPos, 10, 190);

                    points.Add(new Point(xPos, yPos));
                    index++;
                }
            }
            catch { }
        }

        GraphPoints = points;
    }

    private void DownloadAttachment_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string filePath)
        {
            var fullUrl = $"http://localhost:5018{filePath}";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = fullUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}