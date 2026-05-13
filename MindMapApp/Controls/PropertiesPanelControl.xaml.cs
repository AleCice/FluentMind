using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MindMapApp.Models;

namespace MindMapApp.Controls
{
    public sealed partial class PropertiesPanelControl : UserControl
    {
        public PropertiesPanelControl()
        {
            this.InitializeComponent();
            this.DataContextChanged += PropertiesPanelControl_DataContextChanged;
        }

        private void PropertiesPanelControl_DataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
        {
            if (args.NewValue is NodeModel)
            {
                SlideInStoryboard.Begin();
            }
            else
            {
                SlideOutStoryboard.Begin();
            }
        }
    }
}
