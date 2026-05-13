#!/bin/bash
cat << 'INNER' > MindMapApp/Views/MapView.xaml
<?xml version="1.0" encoding="utf-8"?>
<UserControl
    x:Class="MindMapApp.Views.MapView"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:local="using:MindMapApp.Views"
    xmlns:controls="using:MindMapApp.Controls"
    xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
    xmlns:canvas="using:Microsoft.Graphics.Canvas.UI.Xaml"
    mc:Ignorable="d">

    <Grid>
        <!-- Infinite ScrollViewer with Grid Background -->
        <ScrollViewer HorizontalScrollMode="Enabled" HorizontalScrollBarVisibility="Auto"
                      VerticalScrollMode="Enabled" VerticalScrollBarVisibility="Auto"
                      ZoomMode="Enabled" MinZoomFactor="0.2" MaxZoomFactor="3.0">

            <Grid Background="#FAF9F8" Width="4000" Height="4000"> <!-- Large background to simulate infinite canvas -->
                <controls:MapCanvas Nodes="{Binding Nodes}" ViewModel="{Binding}" Width="4000" Height="4000"/>
            </Grid>
        </ScrollViewer>

        <!-- Floating Zoom Controls (Bottom Right) -->
        <Border HorizontalAlignment="Right" VerticalAlignment="Bottom" Margin="24"
                Background="{ThemeResource SystemControlAcrylicElementBrush}"
                CornerRadius="8" BorderBrush="{ThemeResource SurfaceStrokeColorDefaultBrush}" BorderThickness="1">
            <StackPanel Orientation="Horizontal" Padding="4">
                <Button Content="-" Width="32" Height="32" Padding="0" ToolTipService.ToolTip="Zoom Out"/>
                <TextBlock Text="100%" VerticalAlignment="Center" Margin="8,0"/>
                <Button Content="+" Width="32" Height="32" Padding="0" ToolTipService.ToolTip="Zoom In"/>
                <Button Content="[ ]" Width="32" Height="32" Padding="0" Margin="4,0,0,0" ToolTipService.ToolTip="Fit to Screen"/>
            </StackPanel>
        </Border>
    </Grid>
</UserControl>
INNER
