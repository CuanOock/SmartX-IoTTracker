using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SmartX.Api.Models;
using SmartX.Dashboard.Services;
using SmartX.Dashboard.Utils;

namespace SmartX.Dashboard;

public partial class AddSensorWindow : Window
{
    private readonly ApiService _apiService;

    
    public event Action? SensorSaved;

    public AddSensorWindow()
    {
        InitializeComponent();
        _apiService = new ApiService();

        
        this.Closing += (s, e) =>
        {
            e.Cancel = true;
            this.Hide();
        };
    }

    private void BrowseFile_Click(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new OpenFileDialog
        {
            Title = "Select a Configuration or Log File",
            Filter = "All Files (*.*)|*.*|Text Files (*.txt;*.log)|*.txt;*.log|Images (*.png;*.jpg)|*.png;*.jpg"
        };

        if (openFileDialog.ShowDialog() == true)
        {
            FilePathBox.Text = openFileDialog.FileName;
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        // Hide instead of close to preserve state
        this.Hide();
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        var macInput = MacAddressBox.Text.Trim();
        var categoryInput = (CategoryBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        var filePath = FilePathBox.Text;

        var subZone = (SubZoneBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        var zone = (ZoneBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        var facility = (FacilityBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

        var locationParts = new System.Collections.Generic.List<string>();
        if (subZone != "(None)" && !string.IsNullOrEmpty(subZone)) locationParts.Add(subZone);
        if (zone != "(None)" && !string.IsNullOrEmpty(zone)) locationParts.Add(zone);
        if (!string.IsNullOrEmpty(facility)) locationParts.Add(facility);

        var locationInput = string.Join(" -> ", locationParts);

        if (string.IsNullOrWhiteSpace(macInput))
        {
            MessageBox.Show("MAC Address is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!SensorValidator.IsValidMacAddress(macInput))
        {
            MessageBox.Show("Invalid MAC Address. Format must be AA:BB:CC:DD:EE:FF.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!SensorValidator.IsValidDeploymentLocation(locationInput))
        {
            MessageBox.Show("Invalid Deployment Location hierarchy.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (categoryInput == null)
        {
            MessageBox.Show("Please select a Sensor Category.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var newSensor = new Sensor
        {
            MacAddress = macInput,
            DeploymentLocation = locationInput,
            Category = categoryInput
        };

        try
        {
            await _apiService.CreateSensorAsync(newSensor, filePath);

            
            MacAddressBox.Text = "";
            FilePathBox.Text = "";
            FacilityBox.SelectedIndex = 0;
            ZoneBox.SelectedIndex = 0;
            SubZoneBox.SelectedIndex = 0;
            CategoryBox.SelectedIndex = 0;

            SensorSaved?.Invoke(); 
            this.Hide();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to save sensor: {ex.Message}", "API Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}