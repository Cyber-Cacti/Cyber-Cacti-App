using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using CyberCacti.Services;
using CyberCacti.Views;

namespace CyberCacti;

public partial class MainWindow : Window, IAppHost
{
    private AppShell? _shell;

    public AppSession Session { get; } = new();

    public MainWindow()
    {
        InitializeComponent();
        ProgressService.Load(Session);
        ShowLogin();
    }

    public void ShowLogin()
    {
        _shell = null;
        Root.Children.Clear();
        Root.Children.Add(new LoginView(this));
    }

    public void ShowApp(string page = "Home")
    {
        Root.Children.Clear();
        _shell = new AppShell(this);
        Root.Children.Add(_shell);
        _shell.Navigate(page);
    }

    public void Navigate(string page) => _shell?.Navigate(page);

    public async void SaveProgress()
    {
        if (ProgressService.Save(Session))
            return;

        var dialog = new Window
        {
            Title = "Cyber Cacti",
            Width = 380,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
            Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 15,
                Children =
                {
                    new TextBlock
                    {
                        Text = "Your progress could not be saved. Please check your computer's storage permissions.",
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap
                    },
                    new Button
                    {
                        Content = "OK",
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Width = 80
                    }
                }
            }
        };

        if (dialog.Content is StackPanel panel && panel.Children[1] is Button okButton)
            okButton.Click += (_, _) => dialog.Close();

        await dialog.ShowDialog(this);
    }

    protected override void OnClosed(EventArgs e)
    {
        SaveProgress();
        base.OnClosed(e);
    }
}
