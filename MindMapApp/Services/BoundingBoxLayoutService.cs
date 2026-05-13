using MindMapApp.Models;
using System;
using System.Linq;

namespace MindMapApp.Services
{
    public class BoundingBoxLayoutService : IMindMapLayoutService
    {
        private const double HorizontalSpacing = 100;
        private const double VerticalSpacing = 50;

        public void LayoutNodes(NodeModel rootNode, double startX, double startY)
        {
            if (rootNode == null) return;
            CalculateBoundingBox(rootNode);
            PositionNode(rootNode, startX, startY);
        }

        private (double Width, double Height) CalculateBoundingBox(NodeModel node)
        {
            if (node.Children == null || !node.Children.Any())
            {
                // Leaf node bounding box is just its own size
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

            // Remove extra trailing spacing
            if (node.Children.Any())
            {
                totalHeight -= VerticalSpacing;
            }

            // Box includes parent + horizontal spacing + max child width
            double totalWidth = node.Width + HorizontalSpacing + maxWidth;

            // Parent height must be at least as tall as its children's total height
            totalHeight = Math.Max(node.Height, totalHeight);

            return (totalWidth, totalHeight);
        }

        private void PositionNode(NodeModel node, double x, double y)
        {
            node.X = x;
            node.Y = y;

            if (node.Children == null || !node.Children.Any())
            {
                return;
            }

            // Calculate total height of all children to center them vertically relative to parent
            double totalChildrenHeight = 0;
            foreach (var child in node.Children)
            {
                totalChildrenHeight += GetNodeTreeHeight(child) + VerticalSpacing;
            }
            if (node.Children.Any()) totalChildrenHeight -= VerticalSpacing;

            double currentY = y - (totalChildrenHeight / 2) + (node.Height / 2);
            double childX = x + node.Width + HorizontalSpacing;

            foreach (var child in node.Children)
            {
                double childTreeHeight = GetNodeTreeHeight(child);
                // Position child at the vertical center of its tree's allocated space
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
            foreach(var child in node.Children)
            {
                height += GetNodeTreeHeight(child) + VerticalSpacing;
            }
            return height - VerticalSpacing;
        }
    }
}
