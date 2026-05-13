import re

with open('MindMapApp/Views/MainWindow.xaml', 'r') as f:
    content = f.read()

# The sed command replaced a bit too much and left a broken comment or unbalanced tags. Let's fix it cleanly.
# We will use regex to find everything from <controls:PropertiesPanelControl to </Border> and replace it correctly

# Actually let's just find <controls:PropertiesPanelControl and remove the commented stuff after it
pattern = r'<controls:PropertiesPanelControl Grid\.Column="2" DataContext="\{Binding MapViewModel\.SelectedNode\}" \/>\s*<!--.*?<\/Border>'
content = re.sub(pattern, '<controls:PropertiesPanelControl Grid.Column="2" DataContext="{Binding MapViewModel.SelectedNode}" />', content, flags=re.DOTALL)

with open('MindMapApp/Views/MainWindow.xaml', 'w') as f:
    f.write(content)
