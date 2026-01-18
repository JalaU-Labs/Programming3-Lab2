namespace Programming3.Lab2.App.Models;

/// <summary>
/// Represents a TV series in the catalog.
/// </summary>
public class Series : MediaItem
{
    public int Seasons { get; private set; }

    public Series(string title, int releaseYear, int seasons)
        : base(title, releaseYear)
    {
        Seasons = seasons;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Series: {Title} ({ReleaseYear}) - {Seasons} seasons");
    }
}
