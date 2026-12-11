using System;
using System.Collections.Generic;
using System.IO;
using EksiSozlukApp.Models;
using Microsoft.Data.Sqlite;

namespace EksiSozlukApp.Data;

// SQLite veritabanı işlemlerini yöneten tekil (servis) sınıf
public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        var dbPath = Path.Combine(AppContext.BaseDirectory, "eksisozluk.db");
        _connectionString = $"Data Source={dbPath}";
        InitializeDatabase();
    }

    // Tabloları oluşturur ve veritabanı boşsa örnek veriler ekler
    private void InitializeDatabase()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL,
                Role INTEGER NOT NULL,
                ProfileImagePath TEXT
            );
            CREATE TABLE IF NOT EXISTS Topics (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL UNIQUE,
                CreatedAt TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Entries (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                TopicId INTEGER NOT NULL,
                Content TEXT NOT NULL,
                AuthorName TEXT NOT NULL,
                AuthorRole INTEGER NOT NULL,
                Likes INTEGER NOT NULL DEFAULT 0,
                CreatedAt TEXT NOT NULL,
                FOREIGN KEY(TopicId) REFERENCES Topics(Id) ON DELETE CASCADE
            );";
        cmd.ExecuteNonQuery();

        // Varsayılan admin ve kullanıcı hesaplarını ekle
        cmd.CommandText = "SELECT COUNT(*) FROM Users";
        if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
        {
            SeedUsers(conn);
        }

        // Başlangıç verisi yoksa örnek başlık ve entry'ler ekle
        cmd.CommandText = "SELECT COUNT(*) FROM Topics";
        var count = Convert.ToInt32(cmd.ExecuteScalar());
        if (count == 0)
        {
            SeedData(conn);
        }
    }

    private void SeedUsers(SqliteConnection conn)
    {
        var defaults = new[]
        {
            ("admin", "123", (int)UserRole.Admin),
            ("kullanıcı", "123", (int)UserRole.User)
        };

        foreach (var (username, password, role) in defaults)
        {
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Users (Username, Password, Role) VALUES ($u, $p, $r)";
            cmd.Parameters.AddWithValue("$u", username);
            cmd.Parameters.AddWithValue("$p", password);
            cmd.Parameters.AddWithValue("$r", role);
            cmd.ExecuteNonQuery();
        }
    }

    // Kullanıcı girişi doğrular
    public User? Login(string username, string password)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Username, Password, Role, ProfileImagePath FROM Users WHERE Username = $u AND Password = $p";
        cmd.Parameters.AddWithValue("$u", username.Trim());
        cmd.Parameters.AddWithValue("$p", password);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new User
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                Password = reader.GetString(2),
                Role = (UserRole)reader.GetInt32(3),
                ProfileImagePath = reader.IsDBNull(4) ? null : reader.GetString(4)
            };
        }
        return null;
    }

    // Yeni standart kullanıcı kaydı oluşturur
    public (bool Success, string Message) Register(string username, string password)
    {
        var cleanUser = username.Trim();
        if (string.IsNullOrWhiteSpace(cleanUser) || string.IsNullOrWhiteSpace(password))
            return (false, "Kullanıcı adı ve şifre boş olamaz.");

        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var check = conn.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = $u";
        check.Parameters.AddWithValue("$u", cleanUser);
        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
            return (false, "Bu kullanıcı adı zaten alınmış.");

        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Users (Username, Password, Role) VALUES ($u, $p, $r)";
        cmd.Parameters.AddWithValue("$u", cleanUser);
        cmd.Parameters.AddWithValue("$p", password);
        cmd.Parameters.AddWithValue("$r", (int)UserRole.User);
        cmd.ExecuteNonQuery();
        return (true, "Kayıt başarılı! Şimdi giriş yapabilirsiniz.");
    }

    // Kullanıcının şifresini günceller
    public void UpdatePassword(int userId, string newPassword)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Users SET Password = $p WHERE Id = $id";
        cmd.Parameters.AddWithValue("$p", newPassword);
        cmd.Parameters.AddWithValue("$id", userId);
        cmd.ExecuteNonQuery();
    }

    // Kullanıcının profil fotoğrafı yolunu günceller
    public void UpdateProfileImage(int userId, string imagePath)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Users SET ProfileImagePath = $img WHERE Id = $id";
        cmd.Parameters.AddWithValue("$img", imagePath);
        cmd.Parameters.AddWithValue("$id", userId);
        cmd.ExecuteNonQuery();
    }

    // Profil sayfası için belirli bir yazarın tüm entry'lerini getirir
    public List<(string TopicTitle, Entry Entry)> GetEntriesByAuthor(string username)
    {
        var list = new List<(string, Entry)>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT t.Title, e.Id, e.TopicId, e.Content, e.AuthorName, e.AuthorRole, e.Likes, e.CreatedAt
            FROM Entries e
            INNER JOIN Topics t ON e.TopicId = t.Id
            WHERE e.AuthorName = $author
            ORDER BY e.Id DESC";
        cmd.Parameters.AddWithValue("$author", username);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add((reader.GetString(0), new Entry
            {
                Id = reader.GetInt32(1),
                TopicId = reader.GetInt32(2),
                Content = reader.GetString(3),
                AuthorName = reader.GetString(4),
                AuthorRole = (UserRole)reader.GetInt32(5),
                Likes = reader.GetInt32(6),
                CreatedAt = DateTime.Parse(reader.GetString(7))
            }));
        }
        return list;
    }

    private void SeedData(SqliteConnection conn)
    {
        var topics = new[]
        {
            ("avalonia ui", "cross-platform masaüstü uygulama geliştirmek için harika bir .net kütüphanesi. xaml yapısı wpf'e çok benziyor.", "admin_can", (int)UserRole.Admin, 14),
            ("c# 13", "her sürümde daha da temiz ve performanslı hale geliyor. linq ve pattern matching vazgeçilmez.", "yazilimci_ali", (int)UserRole.User, 9),
            ("sqlite", "tek dosyalık veritabanı mucizesi. küçük ve orta ölçekli masaüstü projelerinde sıfır kurulum derdi.", "admin_can", (int)UserRole.Admin, 21),
            ("koyu tema", "gece kod yazarken gözleri yormayan lacivert ve mor tonları en iyisidir.", "tasarimci_ece", (int)UserRole.User, 7)
        };

        foreach (var (title, content, author, role, likes) in topics)
        {
            var insertTopic = conn.CreateCommand();
            insertTopic.CommandText = "INSERT INTO Topics (Title, CreatedAt) VALUES ($title, $date); SELECT last_insert_rowid();";
            insertTopic.Parameters.AddWithValue("$title", title);
            insertTopic.Parameters.AddWithValue("$date", DateTime.Now.ToString("O"));
            var topicId = Convert.ToInt32(insertTopic.ExecuteScalar());

            var insertEntry = conn.CreateCommand();
            insertEntry.CommandText = @"INSERT INTO Entries (TopicId, Content, AuthorName, AuthorRole, Likes, CreatedAt)
                                        VALUES ($tid, $content, $author, $role, $likes, $date)";
            insertEntry.Parameters.AddWithValue("$tid", topicId);
            insertEntry.Parameters.AddWithValue("$content", content);
            insertEntry.Parameters.AddWithValue("$author", author);
            insertEntry.Parameters.AddWithValue("$role", role);
            insertEntry.Parameters.AddWithValue("$likes", likes);
            insertEntry.Parameters.AddWithValue("$date", DateTime.Now.ToString("O"));
            insertEntry.ExecuteNonQuery();
        }
    }

    // Arama filtresine göre başlıkları ve entry sayılarını getirir
    public List<Topic> GetTopics(string search = "")
    {
        var list = new List<Topic>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT t.Id, t.Title, t.CreatedAt, COUNT(e.Id) AS EntryCount
            FROM Topics t
            LEFT JOIN Entries e ON t.Id = e.TopicId
            WHERE t.Title LIKE $search
            GROUP BY t.Id
            ORDER BY EntryCount DESC, t.Id DESC";
        cmd.Parameters.AddWithValue("$search", $"%{search.Trim()}%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Topic
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                CreatedAt = DateTime.Parse(reader.GetString(2)),
                EntryCount = reader.GetInt32(3)
            });
        }
        return list;
    }

    // Seçili başlığa ait entry'leri getirir
    public List<Entry> GetEntriesByTopic(int topicId)
    {
        var list = new List<Entry>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, TopicId, Content, AuthorName, AuthorRole, Likes, CreatedAt
            FROM Entries
            WHERE TopicId = $tid
            ORDER BY Id DESC";
        cmd.Parameters.AddWithValue("$tid", topicId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Entry
            {
                Id = reader.GetInt32(0),
                TopicId = reader.GetInt32(1),
                Content = reader.GetString(2),
                AuthorName = reader.GetString(3),
                AuthorRole = (UserRole)reader.GetInt32(4),
                Likes = reader.GetInt32(5),
                CreatedAt = DateTime.Parse(reader.GetString(6))
            });
        }
        return list;
    }

    // Yeni başlık açar veya var olan başlığın Id'sini döner
    public int CreateOrGetTopic(string title)
    {
        var cleanTitle = title.Trim().ToLowerInvariant();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var checkCmd = conn.CreateCommand();
        checkCmd.CommandText = "SELECT Id FROM Topics WHERE Title = $title";
        checkCmd.Parameters.AddWithValue("$title", cleanTitle);
        var existing = checkCmd.ExecuteScalar();
        if (existing != null) return Convert.ToInt32(existing);

        var insertCmd = conn.CreateCommand();
        insertCmd.CommandText = "INSERT INTO Topics (Title, CreatedAt) VALUES ($title, $date); SELECT last_insert_rowid();";
        insertCmd.Parameters.AddWithValue("$title", cleanTitle);
        insertCmd.Parameters.AddWithValue("$date", DateTime.Now.ToString("O"));
        return Convert.ToInt32(insertCmd.ExecuteScalar());
    }

    // Başlık altına yeni entry ekler
    public void AddEntry(int topicId, string content, User author)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Entries (TopicId, Content, AuthorName, AuthorRole, Likes, CreatedAt)
            VALUES ($tid, $content, $author, $role, 0, $date)";
        cmd.Parameters.AddWithValue("$tid", topicId);
        cmd.Parameters.AddWithValue("$content", content.Trim());
        cmd.Parameters.AddWithValue("$author", author.Username);
        cmd.Parameters.AddWithValue("$role", (int)author.Role);
        cmd.Parameters.AddWithValue("$date", DateTime.Now.ToString("O"));
        cmd.ExecuteNonQuery();
    }

    // Entry beğeni (şükela) sayısını artırır
    public void LikeEntry(int entryId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Entries SET Likes = Likes + 1 WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", entryId);
        cmd.ExecuteNonQuery();
    }

    // Sadece Admin rolündeki kullanıcıların silebilmesi için entry silme metodu
    public void DeleteEntry(int entryId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Entries WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", entryId);
        cmd.ExecuteNonQuery();
    }

    // Sağ panel istatistikleri için toplam başlık ve entry sayısını döner
    public (int TopicCount, int EntryCount) GetStats()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT (SELECT COUNT(*) FROM Topics), (SELECT COUNT(*) FROM Entries)";
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return (reader.GetInt32(0), reader.GetInt32(1));
        }
        return (0, 0);
    }
}
