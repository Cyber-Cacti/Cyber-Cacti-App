using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Controls;
using Avalonia.Media;
using CyberCacti.Services;

namespace CyberCacti.Views;

public partial class ChecklistPage : UserControl
{
    private readonly IAppHost _host;

    public ChecklistPage(IAppHost host)
    {
        _host = host;
        InitializeComponent();
        BuildTasks();
        RefreshProgress();
    }

    private void BuildTasks()
    {
        TaskList.Children.Clear();

        for (int i = 0; i < ConservationActions.Items.Length; i++)
        {
            int index = i;
            var row = new Border
            {
                Background = (Brush)Application.Current!.FindResource("PaleBrush"),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 0, 0, 8),
                BorderBrush = (Brush)Application.Current!.FindResource("LineBrush"),
                BorderThickness = new Thickness(1)
            };

            var check = new CheckBox
            {
                IsChecked = _host.Session.Tasks[i],
                Content = new TextBlock
                {
                    Text = ConservationActions.Items[i],
                    TextWrapping = TextWrapping.Wrap
                }
            };

            check.Checked += (_, _) => SetTask(index, true);
            check.Unchecked += (_, _) => SetTask(index, false);

            row.Child = check;
            TaskList.Children.Add(row);
        }
    }

    private void SetTask(int index, bool value)
    {
        _host.Session.Tasks[index] = value;
        _host.SaveProgress();
        RefreshProgress();
    }

    private void RefreshProgress()
    {
        int done = _host.Session.Tasks.Count(x => x);
        ProgressLabel.Text = $"{done} / 5 completed";
        ProgressBar.Value = done;
        ProgressHint.Text = done == 5
            ? "All done. Thank you for making a difference."
            : "Tick an action when you have completed it.";
    }

    private async void Reset_Click(object sender, RoutedEventArgs e)
    {
        var owner = TopLevel.GetTopLevel(this) as Window;
        if (owner is null)
            return;

        bool confirmed = false;
        var yesButton = new Button { Content = "Yes", Width = 80 };
        var noButton = new Button { Content = "No", Width = 80 };

        var dialog = new Window
        {
            Title = "Reset progress",
            Width = 380,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
            Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(20),
                Spacing = 16,
                Children =
                {
                    new TextBlock
                    {
                        Text = "Are you sure you want to reset all five actions?",
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap
                    },
                    new StackPanel
                    {
                        Orientation = Avalonia.Layout.Orientation.Horizontal,
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
                        Spacing = 10,
                        Children = { yesButton, noButton }
                    }
                }
            }
        };

        yesButton.Click += (_, _) => { confirmed = true; dialog.Close(); };
        noButton.Click += (_, _) => dialog.Close();

        await dialog.ShowDialog(owner);

        if (!confirmed)
            return;

        _host.Session.Tasks = new bool[5];
        _host.SaveProgress();
        BuildTasks();
        RefreshProgress();
    }
}
