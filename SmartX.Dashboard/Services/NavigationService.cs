using System.Windows.Controls;

namespace SmartX.Dashboard.Services;

public static class NavigationService
{
    public static ContentControl? MainContent { get; set; }

    private static DashboardView? _dashboardView;
    private static WorkspaceView? _workspaceView;
    private static CommandStreamView? _commandStreamView;
    private static TopologyView? _topologyView;

    public static void NavigateToDashboard()
    {
        _dashboardView ??= new DashboardView();
        MainContent!.Content = _dashboardView;
    }

    public static void NavigateToWorkspace()
    {
        _workspaceView ??= new WorkspaceView();
        MainContent!.Content = _workspaceView;
    }

    public static void NavigateToCommandStream()
    {
        _commandStreamView ??= new CommandStreamView();
        MainContent!.Content = _commandStreamView;
    }

    public static void NavigateToTopology()
    {
        _topologyView ??= new TopologyView();
        MainContent!.Content = _topologyView;
    }
}