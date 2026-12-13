using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class MainWindow : Window
{
    private const string DataFilePath = "dane/pozycje.txt";
    private readonly List<CatalogItem> _items = new();
    private object? _listScreenContent;

    public MainWindow()
    {
        InitializeComponent();
        _listScreenContent = ScreenHost.Content;
        LoadItems();
    }

    public void ShowListScreen()
    {
        ScreenHost.Content = _listScreenContent;
        LoadItems();
    }

    private void LoadItems()
    {
        _items.Clear();
        ItemsList.Items.Clear();

        if (!File.Exists(DataFilePath))
        {
            StatusText.Text = "Brak pliku dane/pozycje.txt.";
            return;
        }

        foreach (string line in File.ReadAllLines(DataFilePath, Encoding.UTF8))
        {
            AddParsedLine(line);
        }

        StatusText.Text = $"Wczytano pozycji: {_items.Count}";
    }

    private void AddParsedLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return;
        }

        string[] parts = line.Split(';');
        if (parts.Length != 3)
        {
            return;
        }

        if (!int.TryParse(parts[1], out int year) || !int.TryParse(parts[2], out int rating))
        {
            return;
        }

        var item = new CatalogItem(parts[0].Trim(), year, rating);
        _items.Add(item);
        ItemsList.Items.Add(item.ToString());
    }

    private void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        if (ItemsList.SelectedIndex < 0 || ItemsList.SelectedIndex >= _items.Count)
        {
            StatusText.Text = "Wybierz pozycję z listy.";
            return;
        }

        CatalogItem selectedItem = _items[ItemsList.SelectedIndex];
        ScreenHost.Content = new ItemDetailsView(selectedItem, ShowListScreen);
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        ScreenHost.Content = new AddItemView(DataFilePath, ShowListScreen);
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = File.ReadAllLines("dane/pozycje.txt");
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }
}
