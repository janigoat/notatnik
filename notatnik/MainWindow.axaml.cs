using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Avalonia.Controls;

namespace notatnik;

public partial class MainWindow : Window
{
    private const string NotesFile = "notatki.md";
    private readonly List<string> _titles = new();

    public MainWindow()
    {
        InitializeComponent();
        SaveButton.Click += (_, _) => SaveNote();
    }

    private void SaveNote()
    {
        var title = (TitleBox.Text ?? string.Empty).Trim();
        var content = (ContentBox.Text ?? string.Empty).Replace("\r\n", "\n");

        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        var entry = $"## {timestamp} — {title}\n{content}";

        var existing = File.Exists(NotesFile) ? File.ReadAllText(NotesFile) : string.Empty;
        var newText = string.IsNullOrWhiteSpace(existing)
            ? entry
            : entry + "\n\n" + existing;

        File.WriteAllText(NotesFile, newText);

        _titles.Insert(0, title);
        NotesList.ItemsSource = _titles.ToArray();

        TitleBox.Text = string.Empty;
        ContentBox.Text = string.Empty;
    }
}
