using MindMapApp.Models;
using System;
using System.Linq;

namespace MindMapApp.Services
{
    public class LogicChartLayoutService : IMindMapLayoutService
    {
        private const double HorizontalSpacing = 80;
        private const double VerticalSpacing = 20;

        public void LayoutNodes(NodeModel rootNode, double startX, double startY)
        {
            if (rootNode == null) return;
            CalculateBoundingBox(rootNode);
            PositionNode(rootNode, startX, startY);
        }

        // Returns (Width, Height) of the bounding box for the node's entire subtree.
        private (double Width, double Height) CalculateBoundingBox(NodeModel node)
        {
            if (node.Children == null || !node.Children.Any())
            {
                return (node.Width, node.Height);
            }

            double totalHeight = 0;
            double maxWidth = 0;

            foreach (var child in node.Children)
            {
                var childBox = CalculateBoundingBox(child);
                totalHeight += childBox.Height + VerticalSpacing;
                maxWidth = Math.Max(maxWidth, childBox.Width);
            }

            if (node.Children.Any())
            {
                totalHeight -= VerticalSpacing;
            }

            double totalWidth = node.Width + HorizontalSpacing + maxWidth;
            totalHeight = Math.Max(node.Height, totalHeight);

            return (totalWidth, totalHeight);
        }

        private void PositionNode(NodeModel node, double x, double y)
        {
            // Set the node's position.
            node.X = x;
            node.Y = y;

            if (node.Children == null || !node.Children.Any())
            {
                return;
            }

            double totalChildrenHeight = 0;
            foreach (var child in node.Children)
            {
                totalChildrenHeight += GetNodeTreeHeight(child) + VerticalSpacing;
            }
            if (node.Children.Any()) totalChildrenHeight -= VerticalSpacing;

            // Start positioning children from the top of their collective bounding box.
            double currentY = y + (node.Height / 2) - (totalChildrenHeight / 2);
            double childX = x + node.Width + HorizontalSpacing;

            foreach (var child in node.Children)
            {
                double childTreeHeight = GetNodeTreeHeight(child);

                // Position the child such that it is centered vertically within its subtree's allocated height
                double childY = currentY + (childTreeHeight / 2) - (child.Height / 2);

                PositionNode(child, childX, childY);

                currentY += childTreeHeight + VerticalSpacing;
            }
        }

        private double GetNodeTreeHeight(NodeModel node)
        {
            if (node.Children == null || !node.Children.Any())
                return node.Height;

            double height = 0;
            foreach (var child in node.Children)
            {
                height += GetNodeTreeHeight(child) + VerticalSpacing;
            }
            return height - VerticalSpacing;
        }
    }
}
