using SmartX.Api.Models;
using SmartX.Dashboard.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace SmartX.Dashboard;

public partial class CommandStreamView : UserControl, INotifyPropertyChanged
{
    private readonly ApiService _apiService;
    private readonly DispatcherTimer _pollingTimer;
    private readonly DispatcherTimer _searchDebounceTimer;

    public ObservableCollection<Sensor> Devices { get; set; } = new();
    public ICollectionView FilteredDevices { get; set; }
    public ObservableCollection<TelemetryRecord> LiveTelemetry { get; set; } = new();
    public ObservableCollection<PredictiveInsight> Insights { get; set; } = new();
    public ObservableCollection<string> Categories { get; } = new() { "All Categories", "Environmental", "Power Consumption", "Actuator" };

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged(nameof(SearchText));
            FilteredDevices.Refresh();

            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Start();
        }
    }

    private string _selectedCategoryFilter = "All Categories";
    public string SelectedCategoryFilter
    {
        get => _selectedCategoryFilter;
        set
        {
            _selectedCategoryFilter = value;
            OnPropertyChanged(nameof(SelectedCategoryFilter));
            FilteredDevices.Refresh();

            if (value != "All Categories" && value != null)
            {
                _ = _apiService.LogSearchAsync(value);
            }
        }
    }

    private Sensor? _selectedDevice;
    public Sensor? SelectedDevice
    {
        get => _selectedDevice;
        set
        {
            _selectedDevice = value;
            OnPropertyChanged(nameof(SelectedDevice));
        }
    }

    public CommandStreamView()
    {
        InitializeComponent();
        _apiService = new ApiService();
        DataContext = this;

        FilteredDevices = CollectionViewSource.GetDefaultView(Devices);
        FilteredDevices.Filter = FilterDevice;

        _searchDebounceTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _searchDebounceTimer.Tick += async (s, e) =>
        {
            _searchDebounceTimer.Stop();
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                await _apiService.LogSearchAsync(SearchText);
            }
        };

        LoadData();

        _pollingTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        _pollingTimer.Tick += (s, e) => LoadData();
        _pollingTimer.Start();
    }

    private void BackToMainMenu_Click(object sender, RoutedEventArgs e)
    {
        _pollingTimer.Stop();
        NavigationService.NavigateToDashboard();
    }

    private bool FilterDevice(object obj)
    {
        if (obj is not Sensor device) return false;

        bool matchesSearch = string.IsNullOrWhiteSpace(SearchText) ||
                             device.MacAddress.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                             device.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                             device.DeploymentLocation.Contains(SearchText, StringComparison.OrdinalIgnoreCase);

        bool matchesCategory = SelectedCategoryFilter == "All Categories" ||
                               device.Category == SelectedCategoryFilter;

        return matchesSearch && matchesCategory;
    }

    private async void LoadData()
    {
        try
        {
            var devices = await _apiService.GetLiveDevicesAsync();
            var alerts = await _apiService.GetActiveAlertsAsync();
            var offline = await _apiService.GetOfflineSensorsAsync();

            var selectedId = SelectedDevice?.Id;

            Devices.Clear();
            foreach (var d in devices)
            {
                d.IsAlertActive = alerts.Contains(d.Id);
                d.IsOffline = offline.Contains(d.Id);
                Devices.Add(d);
            }

            if (selectedId.HasValue)
            {
                _selectedDevice = Devices.FirstOrDefault(d => d.Id == selectedId.Value);
                OnPropertyChanged(nameof(SelectedDevice));
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load devices: {ex.Message}");
        }

        try
        {
            var telemetry = await _apiService.GetHistoryAsync();
            var latest50 = telemetry.Take(50).ToList();

            LiveTelemetry.Clear();
            foreach (var t in latest50)
            {
                LiveTelemetry.Add(t);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load telemetry: {ex.Message}");
        }

        try
        {
            var insights = await _apiService.GetInsightsAsync();

            Insights.Clear();
            foreach (var i in insights)
            {
                Insights.Add(i);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load insights: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void TriggerPump_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedDevice == null) return;
        await _apiService.IssueCommandAsync(new ManualCommand { SensorId = SelectedDevice.Id, CommandType = "TriggerPump" });
        MessageBox.Show("Pump Triggered!");
    }

    private async void ToggleRelay_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedDevice == null) return;
        await _apiService.IssueCommandAsync(new ManualCommand { SensorId = SelectedDevice.Id, CommandType = "ToggleRelay" });
        MessageBox.Show("Relay Toggled!");
    }

    private async void LogAlert_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedDevice == null) return;

        try
        {
            await _apiService.LogAlertAsync(SelectedDevice.Id);
            MessageBox.Show("Alert logged. Sensor has been turned off.");

            SelectedDevice.IsOffline = true;

            await Task.Delay(200);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}");
        }
    }

    private async void PowerOn_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedDevice == null) return;
        try
        {
            await _apiService.PowerOnSensorAsync(SelectedDevice.Id);
            MessageBox.Show("Sensor powered on and back online.");

            SelectedDevice.IsOffline = false;
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}");
        }
    }

    private async void UndoCommand_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _apiService.UndoLastCommandAsync();
            MessageBox.Show("Last command successfully undone via Stack!");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to undo: {ex.Message}");
        }
    }

    private void ExecuteSuggestion_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is Guid sensorId)
        {
            SelectedDevice = Devices.FirstOrDefault(d => d.Id == sensorId);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}