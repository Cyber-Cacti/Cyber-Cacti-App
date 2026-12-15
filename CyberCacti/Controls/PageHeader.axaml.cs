using Avalonia;
using Avalonia.Controls;

namespace CyberCacti.Controls;

public partial class PageHeader : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<PageHeader, string>(nameof(Title), "");

    public static readonly StyledProperty<string> SubtitleProperty =
        AvaloniaProperty.Register<PageHeader, string>(nameof(Subtitle), "");

    static PageHeader()
    {
        TitleProperty.Changed.AddClassHandler<PageHeader>((x, e) => x.TitleBlock.Text = e.NewValue as string ?? "");
        SubtitleProperty.Changed.AddClassHandler<PageHeader>((x, e) => x.SubtitleBlock.Text = e.NewValue as string ?? "");
    }

    public PageHeader() => InitializeComponent();

    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Subtitle { get => GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
}
