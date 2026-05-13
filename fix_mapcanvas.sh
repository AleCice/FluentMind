#!/bin/bash
cat << 'INNER' > MindMapApp/Controls/MapCanvas.cs
using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.Graphics.Canvas.Text;
using Microsoft.Graphics.Canvas.UI.Xaml;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using MindMapApp.Models;
using MindMapApp.ViewModels;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Numerics;
using Windows.UI;

namespace MindMapApp.Controls
{
    public class MapCanvas : UserControl
    {
        private CanvasControl _canvasControl;

        public static readonly DependencyProperty NodesProperty =
            DependencyProperty.Register("Nodes", typeof(ObservableCollection<NodeModel>), typeof(MapCanvas), new PropertyMetadata(null, OnNodesChanged));

        public ObservableCollection<NodeModel> Nodes
        {
            get => (ObservableCollection<NodeModel>)GetValue(NodesProperty);
            set => SetValue(NodesProperty, value);
        }

        public static readonly DependencyProperty ViewModelProperty =
            DependencyProperty.Register("ViewModel", typeof(MapViewModel), typeof(MapCanvas), new PropertyMetadata(null));

        public MapViewModel ViewModel
        {
            get => (MapViewModel)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        public MapCanvas()
        {
            _canvasControl = new CanvasControl();
            _canvasControl.Draw += OnDraw;
            _canvasControl.PointerPressed += OnPointerPressed;
            this.Content = _canvasControl;
        }

        private static void OnNodesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is MapCanvas canvas)
            {
                if (e.OldValue is ObservableCollection<NodeModel> oldNodes)
                {
                    oldNodes.CollectionChanged -= canvas.OnNodesCollectionChanged;
                    foreach(var n in oldNodes) n.PropertyChanged -= canvas.Node_PropertyChanged;
                }
                if (e.NewValue is ObservableCollection<NodeModel> newNodes)
                {
                    newNodes.CollectionChanged += canvas.OnNodesCollectionChanged;
                    foreach(var n in newNodes) n.PropertyChanged += canvas.Node_PropertyChanged;
                }
                canvas._canvasControl.Invalidate();
            }
        }

        private void OnNodesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach(NodeModel n in e.NewItems) n.PropertyChanged += Node_PropertyChanged;
            }
            if (e.OldItems != null)
            {
                foreach(NodeModel n in e.OldItems) n.PropertyChanged -= Node_PropertyChanged;
            }
            _canvasControl.Invalidate();
        }

        private void Node_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            _canvasControl.Invalidate();
        }

        private void OnDraw(CanvasControl sender, CanvasDrawEventArgs args)
        {
            if (Nodes == null || !Nodes.Any()) return;

            // Draw all connections first so they are behind nodes
            foreach (var node in Nodes)
            {
                DrawConnections(args.DrawingSession, node);
            }

            // Draw all nodes
            foreach (var node in Nodes)
            {
                DrawNodeTree(args.DrawingSession, node);
            }
        }

        private void DrawConnections(Microsoft.Graphics.Canvas.CanvasDrawingSession ds, NodeModel parent)
        {
            foreach (var child in parent.Children)
            {
                // Bezier curve from right of parent to left of child
                Vector2 startPoint = new Vector2((float)(parent.X + parent.Width), (float)(parent.Y + parent.Height / 2));
                Vector2 endPoint = new Vector2((float)child.X, (float)(child.Y + child.Height / 2));

                Vector2 controlPoint1 = new Vector2(startPoint.X + 50, startPoint.Y);
                Vector2 controlPoint2 = new Vector2(endPoint.X - 50, endPoint.Y);

                var pathBuilder = new CanvasPathBuilder(ds.Device);
                pathBuilder.BeginFigure(startPoint);
                pathBuilder.AddCubicBezier(controlPoint1, controlPoint2, endPoint);
                pathBuilder.EndFigure(CanvasFigureLoop.Open);

                var geometry = CanvasGeometry.CreatePath(pathBuilder);
                ds.DrawGeometry(geometry, Microsoft.UI.Colors.Gray, 2.0f);

                DrawConnections(ds, child);
            }
        }

        private void DrawNodeTree(Microsoft.Graphics.Canvas.CanvasDrawingSession ds, NodeModel node)
        {
            DrawNode(ds, node);
            foreach (var child in node.Children)
            {
                DrawNodeTree(ds, child);
            }
        }

        private void DrawNode(Microsoft.Graphics.Canvas.CanvasDrawingSession ds, NodeModel node)
        {
            var rect = new Windows.Foundation.Rect(node.X, node.Y, node.Width, node.Height);

            // Get color from hex (simplified for example)
            Color bgColor = Microsoft.UI.Colors.White;
            try {
                if(!string.IsNullOrEmpty(node.Color) && node.Color.Length == 9) {
                    byte a = System.Convert.ToByte(node.Color.Substring(1, 2), 16);
                    byte r = System.Convert.ToByte(node.Color.Substring(3, 2), 16);
                    byte g = System.Convert.ToByte(node.Color.Substring(5, 2), 16);
                    byte b = System.Convert.ToByte(node.Color.Substring(7, 2), 16);
                    bgColor = Color.FromArgb(a, r, g, b);
                }
            } catch {}

            Color borderColor = node.IsSelected ? Color.FromArgb(255, 0, 90, 158) : Microsoft.UI.Colors.LightGray;
            float borderThickness = node.IsSelected ? 2.0f : 1.0f;

            if (node.Shape == NodeShape.RoundedRectangle)
            {
                ds.FillRoundedRectangle(rect, 8, 8, bgColor);
                ds.DrawRoundedRectangle(rect, 8, 8, borderColor, borderThickness);
            }
            else if (node.Shape == NodeShape.Rectangle)
            {
                ds.FillRectangle(rect, bgColor);
                ds.DrawRectangle(rect, borderColor, borderThickness);
            }
            else if (node.Shape == NodeShape.Ellipse)
            {
                Vector2 center = new Vector2((float)(node.X + node.Width / 2), (float)(node.Y + node.Height / 2));
                ds.FillEllipse(center, (float)node.Width / 2, (float)node.Height / 2, bgColor);
                ds.DrawEllipse(center, (float)node.Width / 2, (float)node.Height / 2, borderColor, borderThickness);
            }
            else if (node.Shape == NodeShape.Underlined)
            {
                // Just text with a line under it
                ds.DrawLine((float)node.X, (float)(node.Y + node.Height), (float)(node.X + node.Width), (float)(node.Y + node.Height), borderColor, borderThickness);
            }

            var textFormat = new CanvasTextFormat
            {
                HorizontalAlignment = CanvasHorizontalAlignment.Center,
                VerticalAlignment = CanvasVerticalAlignment.Center,
                FontSize = 14
            };

            ds.DrawText(node.Text, rect, Microsoft.UI.Colors.Black, textFormat);
        }

        private void OnPointerPressed(object sender, PointerRoutedEventArgs e)
        {
            var point = e.GetCurrentPoint(_canvasControl).Position;
            NodeModel clickedNode = HitTest(Nodes, point.X, point.Y);

            if (ViewModel != null && clickedNode != null)
            {
                ViewModel.SelectNode(clickedNode);
            }
        }

        private NodeModel HitTest(ObservableCollection<NodeModel> nodes, double x, double y)
        {
            if (nodes == null) return null;
            foreach (var node in nodes)
            {
                var hit = HitTestNodeTree(node, x, y);
                if (hit != null) return hit;
            }
            return null;
        }

        private NodeModel HitTestNodeTree(NodeModel node, double x, double y)
        {
            if (x >= node.X && x <= node.X + node.Width && y >= node.Y && y <= node.Y + node.Height)
            {
                return node;
            }

            foreach (var child in node.Children)
            {
                var hit = HitTestNodeTree(child, x, y);
                if (hit != null) return hit;
            }

            return null;
        }
    }
}
INNER
