#!/bin/bash
cat << 'INNER' > MindMapApp/Views/MapView.xaml.cs
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using MindMapApp.ViewModels;
using System.Diagnostics;

namespace MindMapApp.Views
{
    public sealed partial class MapView : UserControl
    {
        public MapView()
        {
            this.InitializeComponent();
            this.Loaded += MapView_Loaded;
            this.IsTabStop = true; // Make it able to receive focus
            this.PointerPressed += MapView_PointerPressed;
        }

        private void MapView_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            this.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
        }

        private void MapView_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            this.Focus(Microsoft.UI.Xaml.FocusState.Pointer);
        }

        protected override void OnKeyDown(KeyRoutedEventArgs e)
        {
            base.OnKeyDown(e);

            if (this.DataContext is MapViewModel vm)
            {
                if (e.Key == VirtualKey.Tab)
                {
                    vm.AddChildNodeCommand.Execute(null);
                    e.Handled = true;
                }
                else if (e.Key == VirtualKey.Enter)
                {
                    vm.AddSiblingNodeCommand.Execute(null);
                    e.Handled = true;
                }
                else if (e.Key == VirtualKey.Delete)
                {
                    vm.DeleteNodeCommand.Execute(null);
                    e.Handled = true;
                }
            }
        }
    }
}
INNER
