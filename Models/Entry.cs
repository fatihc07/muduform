using System;

namespace EksiSozlukApp.Models;

// Sözlük başlığını temsil eden model
public class Topic
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int EntryCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

// Başlık altına yazılan entry (girdi) modeli
public class Entry
{
    public int Id { get; set; }
    public int TopicId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public UserRole AuthorRole { get; set; } = UserRole.User;
    public int Likes { get; set; }
    public DateTime CreatedAt { get; set; }

    // Entry kartında yazar rozetini göstermek için
    public string AuthorBadge => AuthorRole == UserRole.Admin ? "ADMIN" : "YAZAR";
    public string AuthorBadgeColor => AuthorRole == UserRole.Admin ? "#5243F2" : "#4AD991";
    public string FormattedDate => CreatedAt.ToString("dd.MM.yyyy HH:mm");
}
