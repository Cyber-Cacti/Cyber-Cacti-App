using Avalonia;
namespace CyberCacti;
class Program { [System.STAThread] public static void Main(string[] a) => AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(a); }