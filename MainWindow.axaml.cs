using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using EksiSozlukApp.Data;
using EksiSozlukApp.Models;

namespace EksiSozlukApp;

public partial class MainWindow : Window
{
    private readonly DatabaseService _db = new();
    private Topic? _selectedTopic;

    // Varsayılan aktif kullanıcı (Admin ve Yazar arasında geçiş yapılabilir)
    private User _currentUser = new()
    {
        Id = 1,
        Username = "admin_can",
        Role = UserRole.Admin
    };

    public MainWindow()
    {
        InitializeComponent();
        UpdateUserHeader();
        LoadTopics();
    }

    // Üst bardaki kullanıcı adı ve rozet rengini günceller
    private void UpdateUserHeader()
    {
        ActiveUserText.Text = _currentUser.Username;
        UserBadgeText.Text = _currentUser.BadgeText;
        UserBadgeBorder.Background = Brush.Parse(_currentUser.BadgeColor);
    }

    // Sağ paneldeki başlık listesini ve istatistikleri yükler
    private void LoadTopics(string search = "")
    {
        TopicsPanel.Children.Clear();
        var topics = _db.GetTopics(search);

        foreach (var topic in topics)
        {
            var btn = new Button
            {
                Background = _selectedTopic?.Id == topic.Id ? Brush.Parse("#252452") : Brushes.Transparent,
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(10, 8),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch
            };

            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            row.Children.Add(new TextBlock
            {
                Text = topic.Title,
                Foreground = Brushes.White,
                FontSize = 13,
                TextTrimming = TextTrimming.CharacterEllipsis
            });

            var countText = new TextBlock
            {
                Text = topic.EntryCount.ToString(),
                Foreground = Brush.Parse("#4AD991"),
                FontSize = 12,
                FontWeight = FontWeight.Bold
            };
            Grid.SetColumn(countText, 1);
            row.Children.Add(countText);

            btn.Content = row;
            btn.Click += (_, _) => SelectTopic(topic);
            TopicsPanel.Children.Add(btn);
        }

        // İlk açılışta otomatik olarak ilk başlığı seç
        if (_selectedTopic == null && topics.Count > 0)
        {
            SelectTopic(topics[0]);
        }

        var (topicCount, entryCount) = _db.GetStats();
        StatTopicsText.Text = topicCount.ToString();
        StatEntriesText.Text = entryCount.ToString();
    }

    // Seçilen başlığın entry'lerini orta panelde listeler
    private void SelectTopic(Topic topic)
    {
        _selectedTopic = topic;
        NewTopicBox.IsVisible = false;
        SelectedTopicTitle.Text = topic.Title;

        var entries = _db.GetEntriesByTopic(topic.Id);
        SelectedTopicMeta.Text = $"{entries.Count} entry";
        EntriesPanel.Children.Clear();

        foreach (var entry in entries)
        {
            EntriesPanel.Children.Add(CreateEntryCard(entry));
        }
    }

    // Her entry için referans tasarıma uygun koyu kart oluşturur
    private Border CreateEntryCard(Entry entry)
    {
        var card = new Border
        {
            Background = Brush.Parse("#252452"),
            CornerRadius = new CornerRadius(14),
            Padding = new Thickness(14)
        };

        var stack = new StackPanel { Spacing = 10 };

        // Entry metni
        stack.Children.Add(new TextBlock
        {
            Text = entry.Content,
            Foreground = Brushes.White,
            FontSize = 14,
            TextWrapping = TextWrapping.Wrap
        });

        // Alt bilgi satırı: Yazar, Rozet, Tarih, Şükela ve (Admin ise) Sil butonu
        var footer = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,*,Auto,Auto") };

        var authorText = new TextBlock
        {
            Text = entry.AuthorName,
            Foreground = Brush.Parse("#A0A0C0"),
            FontSize = 12,
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center
        };
        footer.Children.Add(authorText);

        var badge = new Border
        {
            Background = Brush.Parse(entry.AuthorBadgeColor),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(6, 2),
            Margin = new Thickness(8, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock
            {
                Text = entry.AuthorBadge,
                FontSize = 10,
                FontWeight = FontWeight.Bold,
                Foreground = Brushes.White
            }
        };
        Grid.SetColumn(badge, 1);
        footer.Children.Add(badge);

        var dateText = new TextBlock
        {
            Text = entry.FormattedDate,
            Foreground = Brush.Parse("#A0A0C0"),
            FontSize = 11,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(10, 0, 0, 0)
        };
        Grid.SetColumn(dateText, 2);
        footer.Children.Add(dateText);

        var likeBtn = new Button
        {
            Content = $"▲ {entry.Likes}",
            Background = Brush.Parse("#1D1C42"),
            Foreground = Brush.Parse("#4AD991"),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(8, 4),
            FontSize = 12
        };
        likeBtn.Click += (_, _) =>
        {
            _db.LikeEntry(entry.Id);
            if (_selectedTopic != null) SelectTopic(_selectedTopic);
        };
        Grid.SetColumn(likeBtn, 3);
        footer.Children.Add(likeBtn);

        // Sadece Admin rozetine sahip kullanıcılar entry silebilir
        if (_currentUser.IsAdmin)
        {
            var deleteBtn = new Button
            {
                Content = "Sil",
                Background = Brush.Parse("#3D1E38"),
                Foreground = Brush.Parse("#FF6B81"),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(8, 4),
                Margin = new Thickness(6, 0, 0, 0),
                FontSize = 12
            };
            deleteBtn.Click += (_, _) =>
            {
                _db.DeleteEntry(entry.Id);
                if (_selectedTopic != null) SelectTopic(_selectedTopic);
                LoadTopics(SearchBox.Text ?? "");
            };
            Grid.SetColumn(deleteBtn, 4);
            footer.Children.Add(deleteBtn);
        }

        stack.Children.Add(footer);
        card.Child = stack;
        return card;
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        LoadTopics(SearchBox.Text ?? "");
    }

    private void NavAgenda_Click(object? sender, RoutedEventArgs e)
    {
        NewTopicBox.IsVisible = false;
        LoadTopics(SearchBox.Text ?? "");
    }

    private void NavNewTopic_Click(object? sender, RoutedEventArgs e)
    {
        NewTopicBox.IsVisible = true;
        NewTopicBox.Focus();
    }

    // Admin ve Standart Yazar rozetleri arasında hızlı geçiş sağlar
    private void NavSwitchRole_Click(object? sender, RoutedEventArgs e)
    {
        if (_currentUser.IsAdmin)
        {
            _currentUser = new User { Id = 2, Username = "yazilimci_ali", Role = UserRole.User };
        }
        else
        {
            _currentUser = new User { Id = 1, Username = "admin_can", Role = UserRole.Admin };
        }

        UpdateUserHeader();
        if (_selectedTopic != null) SelectTopic(_selectedTopic);
        StatusLabel.Text = $"Rol değiştirildi: {_currentUser.BadgeText}";
    }

    private void SubmitEntry_Click(object? sender, RoutedEventArgs e)
    {
        var content = EntryInputBox.Text?.Trim();
        if (string.IsNullOrWhiteSpace(content))
        {
            StatusLabel.Text = "Entry metni boş olamaz.";
            return;
        }

        // Yeni başlık kutusu açıksa önce başlığı oluştur/al
        if (NewTopicBox.IsVisible && !string.IsNullOrWhiteSpace(NewTopicBox.Text))
        {
            var newId = _db.CreateOrGetTopic(NewTopicBox.Text);
            _selectedTopic = new Topic { Id = newId, Title = NewTopicBox.Text.Trim().ToLowerInvariant() };
            NewTopicBox.Text = string.Empty;
            NewTopicBox.IsVisible = false;
        }

        if (_selectedTopic == null)
        {
            StatusLabel.Text = "Lütfen bir başlık seçin veya açın.";
            return;
        }

        _db.AddEntry(_selectedTopic.Id, content, _currentUser);
        EntryInputBox.Text = string.Empty;
        StatusLabel.Text = "Entry eklendi.";
        SelectTopic(_selectedTopic);
        LoadTopics(SearchBox.Text ?? "");
    }
}
