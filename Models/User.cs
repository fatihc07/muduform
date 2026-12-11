namespace EksiSozlukApp.Models;

// Kullanıcı rollerini tanımlayan enum (Admin ve Standart Kullanıcı)
public enum UserRole
{
    User,
    Admin
}

// Sözlük yazarını temsil eden nesne tabanlı model
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public string? ProfileImagePath { get; set; }

    // Arayüzde rozet metni ve rengi için yardımcı özellikler
    public string BadgeText => Role == UserRole.Admin ? "ADMIN" : "YAZAR";
    public string BadgeColor => Role == UserRole.Admin ? "#5243F2" : "#4AD991";
    public bool IsAdmin => Role == UserRole.Admin;
}
