using Avalonia;
using System;

namespace EksiSozlukApp;

internal sealed class Program
{
    // Uygulamanın giriş noktası; Avalonia yaşam döngüsünü başlatır.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
