namespace katalog;

public class CatalogItem
{
    public string Title { get; }
    public int Year { get; }
    public int Rating { get; }

    public CatalogItem(string title, int year, int rating)
    {
        Title = title;
        Year = year;
        Rating = rating;
    }

    public override string ToString()
    {
        return $"{Title} ({Year}) — ocena: {Rating}/10";
    }
}
