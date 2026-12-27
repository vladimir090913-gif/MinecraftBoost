using System.Windows;
using System.Windows.Controls;

namespace MinecraftBoost.App;

public sealed class ProfileNameWindow : Window
{
    private readonly TextBox _nameBox;
    public string ProfileName => _nameBox.Text;

    public ProfileNameWindow()
    {
        Title = "Новый профиль"; Width = 340; Height = 150; ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var panel = new StackPanel { Margin = new Thickness(16) };
        panel.Children.Add(new TextBlock { Text = "Название профиля:", Margin = new Thickness(0, 0, 0, 8) });
        _nameBox = new TextBox { Padding = new Thickness(6) };
        panel.Children.Add(_nameBox);
        var button = new Button { Content = "Создать", Padding = new Thickness(12, 6, 12, 6),
            Margin = new Thickness(0, 12, 0, 0), HorizontalAlignment = HorizontalAlignment.Right, IsDefault = true };
        button.Click += (_, _) => { DialogResult = !string.IsNullOrWhiteSpace(_nameBox.Text); };
        panel.Children.Add(button);
        Content = panel;
    }
}
