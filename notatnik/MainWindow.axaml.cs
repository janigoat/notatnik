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
        LoadTitles();
    }

    private void LoadTitles()
    {
        if (!File.Exists(NotesFile)) return;

        foreach (var line in File.ReadAllLines(NotesFile))
        {
            if (!line.StartsWith("## ", StringComparison.Ordinal)) continue;
            var dash = line.IndexOf(" — ", StringComparison.Ordinal);
            _titles.Add(dash >= 0 ? line[(dash + 3)..] : line[3..]);
        }

        NotesList.ItemsSource = _titles.ToArray();
    }

    private void SaveNote()
    {
        var title = (TitleBox.Text ?? string.Empty).Trim();
        if (title.Length == 0) return;

        var content = (ContentBox.Text ?? string.Empty)
            .Replace("\r\n", "\n")
            .Trim('\n', ' ', '\t');

        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        var entry = $"## {timestamp} — {title}";
        if (content.Length > 0) entry += "\n" + content;

        var existing = File.Exists(NotesFile) ? File.ReadAllText(NotesFile).TrimEnd() : string.Empty;
        var newText = existing.Length == 0 ? entry : entry + "\n\n" + existing;

        try
        {
            File.WriteAllText(NotesFile, newText);
            StatusText.Text = "Zapisano";

            _titles.Insert(0, title);
            NotesList.ItemsSource = _titles.ToArray();

            TitleBox.Text = string.Empty;
            ContentBox.Text = string.Empty;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
        }
    }
}
