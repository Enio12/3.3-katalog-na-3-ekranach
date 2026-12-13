using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class ItemDetailsView : UserControl
{
    private readonly Action? _onBack;

    public ItemDetailsView()
    {
        InitializeComponent();
    }

    public ItemDetailsView(CatalogItem item, Action onBack) : this()
    {
        _onBack = onBack;
        DisplayItem(item);
    }

    private void DisplayItem(CatalogItem item)
    {
        TitleText.Text = item.Title;
        YearText.Text = item.Year.ToString();
        RatingText.Text = $"{item.Rating}/10";
    }

    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        _onBack?.Invoke();
    }
}
