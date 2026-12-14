using SmartX.Dashboard.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SmartX.Dashboard;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
    }

    private void EnterWorkspace_Click(object sender, MouseButtonEventArgs e)
    {
        NavigationService.NavigateToWorkspace();
    }

    private void EnterWorkspace_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.NavigateToWorkspace();
    }

    private void EnterCommandStream_Click(object sender, MouseButtonEventArgs e)
    {
        NavigationService.NavigateToCommandStream();
    }

    private void EnterCommandStream_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.NavigateToCommandStream();
    }

    private void EnterNetworkTopology_Click(object sender, MouseButtonEventArgs e)
    {
        NavigationService.NavigateToTopology();
    }

    private void EnterNetworkTopology_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.NavigateToTopology();
    }
}