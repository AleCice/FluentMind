#!/bin/bash
cat << 'INNER' > MindMapApp/ViewModels/MapViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MindMapApp.Models;
using MindMapApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace MindMapApp.ViewModels
{
    public partial class MapViewModel : ObservableObject
    {
        private readonly IMindMapLayoutService _layoutService;

        [ObservableProperty]
        private ObservableCollection<NodeModel> nodes = new ObservableCollection<NodeModel>();

        [ObservableProperty]
        private NodeModel rootNode;

        [ObservableProperty]
        private NodeModel selectedNode;

        public MapViewModel(IMindMapLayoutService layoutService)
        {
            _layoutService = layoutService;
            InitializeSampleMap();
        }

        private void InitializeSampleMap()
        {
            RootNode = new NodeModel("root", "Project Alpha");

            var child1 = new NodeModel("c1", "Design") { Parent = RootNode };
            var child2 = new NodeModel("c2", "Development") { Parent = RootNode };
            var child3 = new NodeModel("c3", "Marketing") { Parent = RootNode };

            var c11 = new NodeModel("c1-1", "UI Mockups") { Parent = child1 }; child1.Children.Add(c11);
            var c12 = new NodeModel("c1-2", "User Research") { Parent = child1 }; child1.Children.Add(c12);

            var c21 = new NodeModel("c2-1", "Frontend") { Parent = child2 }; child2.Children.Add(c21);
            var c22 = new NodeModel("c2-2", "Backend API") { Parent = child2 }; child2.Children.Add(c22);
            var c23 = new NodeModel("c2-3", "Database") { Parent = child2 }; child2.Children.Add(c23);

            RootNode.Children.Add(child1);
            RootNode.Children.Add(child2);
            RootNode.Children.Add(child3);

            SelectedNode = RootNode;
            RootNode.IsSelected = true;

            RefreshLayout();
            Nodes.Add(RootNode);
        }

        public void SelectNode(NodeModel node)
        {
            if (SelectedNode != null)
            {
                SelectedNode.IsSelected = false;
            }
            SelectedNode = node;
            if (SelectedNode != null)
            {
                SelectedNode.IsSelected = true;
            }
        }

        [RelayCommand]
        private void AddChildNode()
        {
            if (SelectedNode == null) return;
            var newNode = new NodeModel(Guid.NewGuid().ToString(), "New Node") { Parent = SelectedNode };
            SelectedNode.Children.Add(newNode);
            SelectNode(newNode);
            RefreshLayout();
        }

        [RelayCommand]
        private void AddSiblingNode()
        {
            if (SelectedNode == null || SelectedNode.Parent == null) return;
            var parent = SelectedNode.Parent;
            var newNode = new NodeModel(Guid.NewGuid().ToString(), "New Node") { Parent = parent };

            // Insert after the current selected node
            int index = parent.Children.IndexOf(SelectedNode);
            if(index >= 0) {
                parent.Children.Insert(index + 1, newNode);
            } else {
                parent.Children.Add(newNode);
            }
            SelectNode(newNode);
            RefreshLayout();
        }

        [RelayCommand]
        private void DeleteNode()
        {
            if (SelectedNode == null || SelectedNode == RootNode) return; // Prevent deleting root for now

            var parent = SelectedNode.Parent;
            if (parent != null)
            {
                int index = parent.Children.IndexOf(SelectedNode);
                parent.Children.Remove(SelectedNode);

                // Select sibling or parent
                if (parent.Children.Count > 0)
                {
                    int newIndex = Math.Min(index, parent.Children.Count - 1);
                    SelectNode(parent.Children[newIndex]);
                }
                else
                {
                    SelectNode(parent);
                }
            }
            RefreshLayout();
        }

        private void RefreshLayout()
        {
            if (RootNode != null)
            {
                _layoutService.LayoutNodes(RootNode, 500, 2000);
            }
        }
    }
}
INNER
