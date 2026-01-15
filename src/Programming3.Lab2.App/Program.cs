using Programming3.Lab2.App.Models;
using Programming3.Lab2.App.Services;

Console.WriteLine("Programming 3 - Lab 2");
Console.WriteLine("String Management Demo");
Console.WriteLine();

Console.Write("Enter a text: ");
string input = Console.ReadLine() ?? string.Empty;

ManagedString managedString = new ManagedString(input);
StringProcessor processor = new StringProcessor(managedString);

Console.WriteLine();
Console.WriteLine($"Length: {managedString.GetLength()}");
Console.WriteLine($"Uppercase: {managedString.ToUpperCase()}");
Console.WriteLine($"Split and Join: {processor.SplitAndJoin()}");

Console.WriteLine();
Console.Write("Enter start index for substring: ");
int startIndex = int.Parse(Console.ReadLine() ?? "0");

Console.Write("Enter length for substring: ");
int length = int.Parse(Console.ReadLine() ?? "0");

Console.WriteLine($"Substring: {processor.GetSubstring(startIndex, length)}");

Console.WriteLine();
Console.Write("Enter text to compare: ");
string compareText = Console.ReadLine() ?? string.Empty;

Console.WriteLine($"Ignore case comparison result: {processor.CompareIgnoreCase(compareText)}");

Console.WriteLine();
Console.Write("Enter substring to search: ");
string searchText = Console.ReadLine() ?? string.Empty;

Console.WriteLine($"Contains substring: {processor.ContainsSubstring(searchText)}");
