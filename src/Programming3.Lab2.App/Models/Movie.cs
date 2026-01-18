namespace Programming3.Lab2.App.Models;

/// <summary>
/// Represents a movie in the catalog.
/// </summary>
public class Movie : MediaItem
{
    public int DurationMinutes { get; private set; }

    public Movie(string title, int releaseYear, int durationMinutes)
        : base(title, releaseYear)
    {
        DurationMinutes = durationMinutes;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Movie: {Title} ({ReleaseYear}) - {DurationMinutes} minutes");
    }
}
