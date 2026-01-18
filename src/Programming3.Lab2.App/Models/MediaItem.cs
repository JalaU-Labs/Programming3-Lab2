namespace Programming3.Lab2.App.Models;

/// <summary>
/// Base class for media catalog items.
/// Demonstrates abstraction and encapsulation.
/// </summary>
public abstract class MediaItem
{
    public string Title { get; protected set; }
    public int ReleaseYear { get; protected set; }

    protected MediaItem(string title, int releaseYear)
    {
        Title = title;
        ReleaseYear = releaseYear;
    }

    public abstract void DisplayInfo();

    public void UpdateTitle(string newTitle)
    {
        Title = newTitle;
    }
}
