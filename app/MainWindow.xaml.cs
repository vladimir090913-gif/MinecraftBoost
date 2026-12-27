using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace MinecraftBoost.App;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<string> _profiles = new();
    private readonly string _appDataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MinecraftBoost", "profiles.json");
    private bool _loading;

    private sealed class Profile
    {
        public bool BoostFps { get; set; } = true;
        public bool ReduceLag { get; set; } = true;
        public bool OptimizeChunks { get; set; } = true;
        public bool ReduceParticles { get; set; } = true;
        public bool ReduceGraphics { get; set; } = true;
        public bool OptimizeMemory { get; set; } = true;
    }
    private sealed class AppData
    {
        public string GameFolder { get; set; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft");
        public string SelectedProfile { get; set; } = "Мой режим";
        public Dictionary<string, Profile> Profiles { get; set; } = new();
    }

    private AppData _data = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadData();
        ProfileBox.ItemsSource = _profiles;
        ProfileBox.SelectedItem = _data.SelectedProfile;
        if (ProfileBox.SelectedIndex < 0 && _profiles.Count > 0) ProfileBox.SelectedIndex = 0;
        GameFolderBox.Text = _data.GameFolder;
        LoadSelectedProfile();
    }

    private void LoadData()
    {
        try {
            if (File.Exists(_appDataPath))
                _data = JsonSerializer.Deserialize<AppData>(File.ReadAllText(_appDataPath)) ?? new AppData();
        } catch { _data = new AppData(); }
        if (_data.Profiles.Count == 0) _data.Profiles["Мой режим"] = new Profile();
        foreach (var name in _data.Profiles.Keys.OrderBy(x => x)) _profiles.Add(name);
        if (!_profiles.Contains(_data.SelectedProfile)) _data.SelectedProfile = _profiles.First();
    }

    private void ProfileBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || ProfileBox.SelectedItem is not string name) return;
        _data.SelectedProfile = name;
        LoadSelectedProfile();
    }

    private void LoadSelectedProfile()
    {
        if (ProfileBox.SelectedItem is not string name || !_data.Profiles.TryGetValue(name, out var p)) return;
        _loading = true;
        BoostFpsBox.IsChecked = p.BoostFps;
        ReduceLagBox.IsChecked = p.ReduceLag;
        OptimizeChunksBox.IsChecked = p.OptimizeChunks;
        ReduceParticlesBox.IsChecked = p.ReduceParticles;
        ReduceGraphicsBox.IsChecked = p.ReduceGraphics;
        OptimizeMemoryBox.IsChecked = p.OptimizeMemory;
        _loading = false;
    }

    private Profile ReadControls() => new()
    {
        BoostFps = BoostFpsBox.IsChecked == true,
        ReduceLag = ReduceLagBox.IsChecked == true,
        OptimizeChunks = OptimizeChunksBox.IsChecked == true,
        ReduceParticles = ReduceParticlesBox.IsChecked == true,
        ReduceGraphics = ReduceGraphicsBox.IsChecked == true,
        OptimizeMemory = OptimizeMemoryBox.IsChecked == true
    };

    private void NewProfile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ProfileNameWindow { Owner = this };
        if (dialog.ShowDialog() != true || string.IsNullOrWhiteSpace(dialog.ProfileName)) return;
        var name = dialog.ProfileName.Trim();
        if (_data.Profiles.ContainsKey(name)) {
            MessageBox.Show("Профиль с таким названием уже существует.", "Minecraft Boost");
            return;
        }
        _data.Profiles[name] = ReadControls();
        _profiles.Add(name);
        ProfileBox.SelectedItem = name;
        StatusText.Text = "Создан профиль «" + name + "». Нажми «Сохранить настройки».";
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog { Title = "Выбери папку Minecraft" };
        if (dialog.ShowDialog() == true) GameFolderBox.Text = dialog.FolderName;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (ProfileBox.SelectedItem is not string name) return;
        var gameFolder = GameFolderBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(gameFolder)) {
            MessageBox.Show("Укажи папку Minecraft.", "Minecraft Boost");
            return;
        }
        try {
            _data.GameFolder = gameFolder;
            _data.SelectedProfile = name;
            _data.Profiles[name] = ReadControls();
            Directory.CreateDirectory(Path.GetDirectoryName(_appDataPath)!);
            File.WriteAllText(_appDataPath, JsonSerializer.Serialize(_data, new JsonSerializerOptions { WriteIndented = true }));
            Directory.CreateDirectory(Path.Combine(gameFolder, "config", "minecraftboost"));
            var p = _data.Profiles[name];
            var settings = new {
                profile = name, boostFps = p.BoostFps, reduceLag = p.ReduceLag,
                optimizeChunks = p.OptimizeChunks, reduceParticles = p.ReduceParticles,
                reduceGraphics = p.ReduceGraphics, optimizeMemory = p.OptimizeMemory
            };
            File.WriteAllText(Path.Combine(gameFolder, "config", "minecraftboost", "settings.json"),
                JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
            StatusText.Text = "Сохранено! Мод прочитает настройки автоматически.";
        } catch (Exception ex) {
            MessageBox.Show("Не удалось сохранить настройки:\n" + ex.Message, "Minecraft Boost");
        }
    }
}
