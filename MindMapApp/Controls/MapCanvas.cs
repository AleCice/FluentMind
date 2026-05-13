using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using MindMapApp.Models;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Windows.Foundation;

namespace MindMapApp.Controls
{
    public class MapCanvas : Canvas
    {
        public static readonly DependencyProperty NodesProperty =
            DependencyProperty.Register("Nodes", typeof(ObservableCollection<NodeModel>), typeof(MapCanvas), new PropertyMetadata(null, OnNodesChanged));

        public ObservableCollection<NodeModel> Nodes
        {
            get => (ObservableCollection<NodeModel>)GetValue(NodesProperty);
            set => SetValue(NodesProperty, value);
        }

        private static void OnNodesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is MapCanvas canvas)
            {
                if (e.OldValue is ObservableCollection<NodeModel> oldNodes)
                {
                    oldNodes.CollectionChanged -= canvas.OnNodesCollectionChanged;
                }
                if (e.NewValue is ObservableCollection<NodeModel> newNodes)
                {
                    newNodes.CollectionChanged += canvas.OnNodesCollectionChanged;
                }
                canvas.RenderNodes();
            }
        }

        private void OnNodesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            RenderNodes();
        }

        private void RenderNodes()
        {
            Children.Clear();
            if (Nodes == null) return;

            foreach (var node in Nodes)
            {
                // Draw connecting lines first so they are behind nodes
                DrawConnections(node);
            }

            foreach (var node in Nodes)
            {
                DrawNode(node);
            }
        }

        private void DrawNode(NodeModel node)
        {
            var border = new Border
            {
                Width = node.Width,
                Height = node.Height,
                Background = new SolidColorBrush(Microsoft.UI.Colors.White),
                BorderBrush = node.IsSelected ? new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 90, 158)) : new SolidColorBrush(Microsoft.UI.Colors.LightGray),
                BorderThickness = new Thickness(node.IsSelected ? 2 : 1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(8),
                Tag = node // Store reference to model
            };

            // Basic text inside node
            var textBlock = new TextBlock
            {
                Text = node.Text,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = new SolidColorBrush(Microsoft.UI.Colors.Black)
            };
            border.Child = textBlock;

            // Position on canvas
            Canvas.SetLeft(border, node.X);
            Canvas.SetTop(border, node.Y);

            // Add basic interaction
            border.PointerPressed += OnNodePointerPressed;

            Children.Add(border);

            // Draw children nodes recursively
            foreach(var child in node.Children)
            {
                DrawNode(child);
            }
        }

        private void DrawConnections(NodeModel parent)
        {
            foreach (var child in parent.Children)
            {
                var line = new Path
                {
                    Stroke = new SolidColorBrush(Microsoft.UI.Colors.Gray),
                    StrokeThickness = 2
                };

                var geometry = new PathGeometry();
                var figure = new PathFigure
                {
                    StartPoint = new Point(parent.X + parent.Width, parent.Y + (parent.Height / 2))
                };

                // Bezier curve connecting nodes
                var segment = new BezierSegment
                {
                    Point1 = new Point(parent.X + parent.Width + 50, parent.Y + (parent.Height / 2)),
                    Point2 = new Point(child.X - 50, child.Y + (child.Height / 2)),
                    Point3 = new Point(child.X, child.Y + (child.Height / 2))
                };

                figure.Segments.Add(segment);
                geometry.Figures.Add(figure);
                line.Data = geometry;

                Children.Add(line);

                DrawConnections(child);
            }
        }

        private void OnNodePointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is NodeModel clickedNode)
            {
                // Clear selection
                ClearSelection(Nodes);
                clickedNode.IsSelected = true;
                RenderNodes();
            }
        }

        private void ClearSelection(ObservableCollection<NodeModel> nodes)
        {
            if (nodes == null) return;
            foreach (var n in nodes)
            {
                n.IsSelected = false;
                ClearSelection(n.Children);
            }
        }
    }
}
