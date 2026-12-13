using System;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class AddItemView : UserControl
{
    private readonly string _dataFilePath = "dane/pozycje.txt";
    private readonly Action? _onClose;

    public AddItemView()
    {
        InitializeComponent();
    }

    public AddItemView(string dataFilePath, Action onClose) : this()
    {
        _dataFilePath = dataFilePath;
        _onClose = onClose;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (!TryBuildItem(out CatalogItem? item, out string error))
        {
            ErrorText.Text = error;
            return;
        }

        if (TryAppendItem(item!))
        {
            _onClose?.Invoke();
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        _onClose?.Invoke();
    }

    private bool TryBuildItem(out CatalogItem? item, out string error)
    {
        item = null;
        if (!TryReadTitle(TitleInput.Text, out string title, out error))
            return false;
        if (!TryReadIntInRange(YearInput.Text, 1, 2100, "Podaj poprawny rok (1–2100).", out int year, out error))
            return false;
        if (!TryReadIntInRange(RatingInput.Text, 1, 10, "Ocena musi być liczbą całkowitą od 1 do 10.", out int rating, out error))
            return false;

        item = new CatalogItem(title, year, rating);
        return true;
    }

    private static bool TryReadTitle(string? rawTitle, out string title, out string error)
    {
        title = (rawTitle ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(title))
        {
            error = "Podaj tytuł pozycji.";
            return false;
        }
        if (title.IndexOfAny(new[] { ';', '\r', '\n' }) >= 0)
        {
            error = "Tytuł nie może zawierać średnika ani nowej linii.";
            return false;
        }
        error = string.Empty;
        return true;
    }

    private static bool TryReadIntInRange(string? rawValue, int min, int max, string errorMessage, out int value, out string error)
    {
        if (!int.TryParse((rawValue ?? string.Empty).Trim(), out value) || value < min || value > max)
        {
            error = errorMessage;
            return false;
        }
        error = string.Empty;
        return true;
    }

    private bool TryAppendItem(CatalogItem item)
    {
        try
        {
            EnsureDirectoryExists();
            string prefix = NeedsLeadingNewLine() ? Environment.NewLine : string.Empty;
            string line = $"{item.Title};{item.Year};{item.Rating}";
            File.AppendAllText(_dataFilePath, $"{prefix}{line}{Environment.NewLine}", Encoding.UTF8);
            return true;
        }
        catch (IOException)
        {
            ErrorText.Text = "Nie udało się zapisać pozycji do pliku.";
            return false;
        }
    }

    private void EnsureDirectoryExists()
    {
        string? directory = Path.GetDirectoryName(_dataFilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    private bool NeedsLeadingNewLine()
    {
        if (!File.Exists(_dataFilePath))
        {
            return false;
        }
        string content = File.ReadAllText(_dataFilePath, Encoding.UTF8);
        return content.Length > 0 && !content.EndsWith('\n') && !content.EndsWith('\r');
    }
}
