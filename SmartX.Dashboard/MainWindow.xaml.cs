using System.Windows;
using SmartX.Dashboard.Services;

namespace SmartX.Dashboard;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        NavigationService.MainContent = MainContent;
        NavigationService.NavigateToDashboard();
    }
}