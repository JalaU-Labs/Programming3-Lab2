using Programming3.Lab2.App.Models;

List<MediaItem> catalog = new();

bool running = true;

while (running)
{
    Console.WriteLine("Media Catalog");
    Console.WriteLine("1. Add");
    Console.WriteLine("2. Show");
    Console.WriteLine("3. Edit");
    Console.WriteLine("4. Remove");
    Console.WriteLine("5. Exit");
    Console.Write("Select an option: ");

    string option = Console.ReadLine() ?? string.Empty;

    switch (option)
    {
        case "1":
            AddItem(catalog);
            break;

        case "2":
            ShowItems(catalog);
            break;

        case "3":
            EditItem(catalog);
            break;

        case "4":
            RemoveItem(catalog);
            break;

        case "5":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}

static void AddItem(List<MediaItem> catalog)
{
    Console.Write("Enter title: ");
    string title = Console.ReadLine() ?? string.Empty;

    Console.Write("Enter release year: ");
    int year = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Is it a Movie or Series? (M/S): ");
    string type = Console.ReadLine() ?? string.Empty;

    if (type.Equals("M", StringComparison.OrdinalIgnoreCase))
    {
        Console.Write("Enter duration in minutes: ");
        int duration = int.Parse(Console.ReadLine() ?? "0");
        catalog.Add(new Movie(title, year, duration));
    }
    else if (type.Equals("S", StringComparison.OrdinalIgnoreCase))
    {
        Console.Write("Enter number of seasons: ");
        int seasons = int.Parse(Console.ReadLine() ?? "0");
        catalog.Add(new Series(title, year, seasons));
    }
}

static void ShowItems(List<MediaItem> catalog)
{
    if (!catalog.Any())
    {
        Console.WriteLine("Catalog is empty.");
        return;
    }

    foreach (MediaItem item in catalog)
    {
        item.DisplayInfo();
    }
}

static void EditItem(List<MediaItem> catalog)
{
    Console.Write("Enter title to edit: ");
    string search = Console.ReadLine() ?? string.Empty;

    MediaItem? item = catalog.FirstOrDefault(
        i => i.Title.Equals(search, StringComparison.OrdinalIgnoreCase));

    if (item == null)
    {
        Console.WriteLine("Item not found.");
        return;
    }

    Console.Write("Enter new title: ");
    item.UpdateTitle(Console.ReadLine() ?? item.Title);
}

static void RemoveItem(List<MediaItem> catalog)
{
    Console.Write("Enter title to remove: ");
    string search = Console.ReadLine() ?? string.Empty;

    MediaItem? item = catalog.FirstOrDefault(
        i => i.Title.Equals(search, StringComparison.OrdinalIgnoreCase));

    if (item != null)
    {
        catalog.Remove(item);
        Console.WriteLine("Item removed.");
    }
}
