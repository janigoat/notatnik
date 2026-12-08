using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;

namespace notatnik;

public partial class MainWindow : Window
{
    private const string NotesFile = "notatki.txt";
    private readonly List<string> _titles = new();

    public MainWindow()
    {
        InitializeComponent();
        SaveButton.Click += (_, _) => SaveNote();
    }

    private void SaveNote()
    {
        var title = TitleBox.Text ?? string.Empty;
        var content = (ContentBox.Text ?? string.Empty).Replace("\r\n", " ").Replace('\n', ' ');

        var line = $"{title}: {content}";
        File.AppendAllText(NotesFile, line + "\n");

        _titles.Add(title);
        NotesList.ItemsSource = _titles.ToArray();

        TitleBox.Text = string.Empty;
        ContentBox.Text = string.Empty;
    }
}
