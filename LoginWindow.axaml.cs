using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using EksiSozlukApp.Data;

namespace EksiSozlukApp;

public partial class LoginWindow : Window
{
    private readonly DatabaseService _db = new();

    public LoginWindow()
    {
        InitializeComponent();
    }

    private void Login_Click(object? sender, RoutedEventArgs e)
    {
        var user = _db.Login(UsernameBox.Text ?? "", PasswordBox.Text ?? "");
        if (user == null)
        {
            MessageLabel.Foreground = Brush.Parse("#FF6B81");
            MessageLabel.Text = "Kullanıcı adı veya şifre hatalı.";
            return;
        }

        // Giriş başarılı: ana pencereyi aktif kullanıcı ile aç
        var main = new MainWindow(user);
        main.Show();
        Close();
    }

    private void Register_Click(object? sender, RoutedEventArgs e)
    {
        var (success, msg) = _db.Register(UsernameBox.Text ?? "", PasswordBox.Text ?? "");
        MessageLabel.Foreground = Brush.Parse(success ? "#4AD991" : "#FF6B81");
        MessageLabel.Text = msg;
    }
}
