using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using SmartX.Api.Models;
using SmartX.Dashboard.Models;
using SmartX.Dashboard.Services;

namespace SmartX.Dashboard;

public partial class TopologyView : UserControl, INotifyPropertyChanged
{
    private readonly ApiService _apiService;
    private MeshGraphResponse _currentGraph = new();
    private Dictionary<string, Point> _nodePositions = new();

    public ObservableCollection<TelemetryRecord> QueryResults { get; set; } = new();

    public TopologyView()
    {
        InitializeComponent();
        _apiService = new ApiService();
        DataContext = this;

        StartDatePicker.SelectedDate = DateTime.Today;
        EndDatePicker.SelectedDate = DateTime.Today;

        _ = RefreshMeshAsync();
    }

    private void BackToMainMenu_Click(object sender, RoutedEventArgs e) => NavigationService.NavigateToDashboard();

    private void MeshCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => DrawGraph();

    private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source is TabControl tabControl && tabControl.SelectedIndex == 0)
        {
            DrawGraph();
        }
    }

    private async void RefreshMesh_Click(object sender, RoutedEventArgs e) => await RefreshMeshAsync();

    private async System.Threading.Tasks.Task RefreshMeshAsync()
    {
        StatusText.Text = "Loading mesh...";
        _currentGraph = await _apiService.GetMeshGraphAsync();

        StartNodeCombo.ItemsSource = _currentGraph.Graph.Keys.ToList();
        TargetNodeCombo.ItemsSource = _currentGraph.Graph.Keys.ToList();

        if (_currentGraph.Graph.Any())
        {
            StartNodeCombo.SelectedIndex = 0;
            TargetNodeCombo.SelectedIndex = _currentGraph.Graph.Count > 1 ? 1 : 0;
        }

        DrawGraph();
        StatusText.Text = "Mesh Loaded. Click an algorithm to visualize.";
    }

    private void DrawGraph(List<MeshEdgeDto>? highlightedEdges = null, List<string>? highlightedNodes = null)
    {
        MeshCanvas.Children.Clear();
        _nodePositions.Clear();

        if (MeshCanvas.ActualWidth == 0 || MeshCanvas.ActualHeight == 0) return;

        var nodes = _currentGraph.Nodes;
        if (nodes.Count == 0) return;

        double centerX = MeshCanvas.ActualWidth / 2;
        double centerY = MeshCanvas.ActualHeight / 2;
        // Radius for facilities
        double facilityRadius = Math.Min(centerX, centerY) * 0.6;
        // Radius for nodes within a facility
        double nodeRadius = 60; 

        // Group nodes by Facility
        var facilityGroups = nodes.GroupBy(n => n.Facility).ToList();
        int facilityCount = facilityGroups.Count;

        for (int i = 0; i < facilityCount; i++)
        {
            var group = facilityGroups[i];

            // Calculate facility center position
            double facilityAngle = (2 * Math.PI / facilityCount) * i;
            double facX = centerX + facilityRadius * Math.Cos(facilityAngle);
            double facY = centerY + facilityRadius * Math.Sin(facilityAngle);

            // Draw Facility Label
            var facLabel = new TextBlock
            {
                Text = group.Key,
                Foreground = Brushes.Gray,
                FontSize = 16,
                FontWeight = FontWeights.Bold
            };
            Canvas.SetLeft(facLabel, facX - 30);
            Canvas.SetTop(facLabel, facY - 100);
            MeshCanvas.Children.Add(facLabel);

            // Position nodes within the facility
            var nodeList = group.ToList();
            for (int j = 0; j < nodeList.Count; j++)
            {
                double nodeAngle = (2 * Math.PI / nodeList.Count) * j;
                double nx = facX + nodeRadius * Math.Cos(nodeAngle);
                double ny = facY + nodeRadius * Math.Sin(nodeAngle);
                _nodePositions[nodeList[j].MacAddress] = new Point(nx, ny);
            }
        }

        // Draw Edges and Weights
        foreach (var source in _currentGraph.Graph)
        {
            foreach (var edge in source.Value)
            {
                if (!_nodePositions.ContainsKey(edge.SourceMac) || !_nodePositions.ContainsKey(edge.DestinationMac)) continue;

                var p1 = _nodePositions[edge.SourceMac];
                var p2 = _nodePositions[edge.DestinationMac];

                bool isHighlighted = highlightedEdges != null &&
                    highlightedEdges.Any(e => (e.SourceMac == edge.SourceMac && e.DestinationMac == edge.DestinationMac) ||
                                              (e.SourceMac == edge.DestinationMac && e.DestinationMac == edge.SourceMac));

                // Draw Line
                var line = new Line
                {
                    X1 = p1.X,
                    Y1 = p1.Y,
                    X2 = p2.X,
                    Y2 = p2.Y,
                    Stroke = isHighlighted ? Brushes.LimeGreen : new SolidColorBrush(Color.FromRgb(51, 65, 85)),
                    StrokeThickness = isHighlighted ? 4 : 1.5,
                    Opacity = isHighlighted ? 1 : 0.5
                };
                MeshCanvas.Children.Add(line);

                // Draw Weight Text (Dijkstra/Prim visualisation)
                var weightText = new TextBlock
                {
                    Text = edge.Weight.ToString(),
                    Foreground = isHighlighted ? Brushes.LimeGreen : Brushes.Gray,
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Background = new SolidColorBrush(Color.FromRgb(26, 20, 40)) 
                };
                Canvas.SetLeft(weightText, (p1.X + p2.X) / 2);
                Canvas.SetTop(weightText, (p1.Y + p2.Y) / 2);
                MeshCanvas.Children.Add(weightText);
            }
        }

        
        foreach (var node in nodes)
        {
            if (!_nodePositions.ContainsKey(node.MacAddress)) continue;

            var pos = _nodePositions[node.MacAddress];
            bool isHighlighted = highlightedNodes != null && highlightedNodes.Contains(node.MacAddress);

            var ellipse = new Ellipse
            {
                Width = isHighlighted ? 26 : 18,
                Height = isHighlighted ? 26 : 18,
                Fill = isHighlighted ? Brushes.LimeGreen : new SolidColorBrush(Color.FromRgb(139, 92, 246)),
                ToolTip = $"{node.MacAddress}\n{node.Category}"
            };

            Canvas.SetLeft(ellipse, pos.X - ellipse.Width / 2);
            Canvas.SetTop(ellipse, pos.Y - ellipse.Height / 2);
            MeshCanvas.Children.Add(ellipse);

            var text = new TextBlock
            {
                Text = node.MacAddress.Substring(node.MacAddress.Length - 5),
                Foreground = Brushes.White,
                FontSize = 9,
                FontWeight = FontWeights.Bold
            };
            Canvas.SetLeft(text, pos.X - 12);
            Canvas.SetTop(text, pos.Y + 12);
            MeshCanvas.Children.Add(text);
        }
    }

    private async void Bfs_Click(object sender, RoutedEventArgs e)
    {
        if (StartNodeCombo.SelectedItem == null || TargetNodeCombo.SelectedItem == null) return;
        string start = StartNodeCombo.SelectedItem.ToString()!;
        string target = TargetNodeCombo.SelectedItem.ToString()!;

        var path = await _apiService.GetBfsPathAsync(start, target);

        if (path.Count > 0)
        {
            StatusText.Text = $"BFS Shortest Path found: {path.Count} hops";
            var pathEdges = new List<MeshEdgeDto>();
            for (int i = 0; i < path.Count - 1; i++)
                pathEdges.Add(new MeshEdgeDto { SourceMac = path[i], DestinationMac = path[i + 1] });
            DrawGraph(pathEdges, path);
        }
        else
        {
            StatusText.Text = "No path found (Network partitioned).";
            DrawGraph();
        }
    }

    private async void Dfs_Click(object sender, RoutedEventArgs e)
    {
        if (StartNodeCombo.SelectedItem == null) return;
        string start = StartNodeCombo.SelectedItem.ToString()!;
        var reachable = await _apiService.GetDfsReachableAsync(start);
        StatusText.Text = $"DFS found {reachable.Count} reachable nodes out of {_currentGraph.Graph.Count}.";
        DrawGraph(null, reachable);
    }

    private async void Mst_Click(object sender, RoutedEventArgs e)
    {
        if (StartNodeCombo.SelectedItem == null) return;
        string start = StartNodeCombo.SelectedItem.ToString()!;

        var mst = await _apiService.GetMstAsync(start);
        StatusText.Text = $"Prim's MST calculated. Total edges: {mst.Count}";

        
        var mstNodes = new HashSet<string>();
        foreach (var edge in mst)
        {
            mstNodes.Add(edge.SourceMac);
            mstNodes.Add(edge.DestinationMac);
        }
        mstNodes.Add(start); 

        
        DrawGraph(mst, mstNodes.ToList());
    }

    private async void SearchTree_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var startDate = StartDatePicker.SelectedDate ?? DateTime.Today;
            var endDate = EndDatePicker.SelectedDate ?? DateTime.Today;
            if (!TimeSpan.TryParse(StartTimeBox.Text, out var startTime)) startTime = TimeSpan.Zero;
            if (!TimeSpan.TryParse(EndTimeBox.Text, out var endTime)) endTime = new TimeSpan(23, 59, 59);

            var results = await _apiService.GetHistoricalRangeAsync(startDate.Add(startTime), endDate.Add(endTime));
            QueryResults.Clear();
            foreach (var record in results) QueryResults.Add(record);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to query data: {ex.Message}");
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}