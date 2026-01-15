using Programming3.Lab2.App.Models;
using Programming3.Lab2.App.Services;

Console.WriteLine("=== Programming 3 - Lab 2 ===");
Console.WriteLine("User Profile and String Manipulation Demo");
Console.WriteLine();

Console.Write("Enter first name: ");
string firstName = Console.ReadLine() ?? string.Empty;

Console.Write("Enter last name: ");
string lastName = Console.ReadLine() ?? string.Empty;

Console.Write("Enter age: ");
int age = int.Parse(Console.ReadLine() ?? "0");

UserProfile user = new UserProfile(firstName, lastName, age);

Console.WriteLine();
Console.WriteLine($"Full Name: {user.GetFullName()}");
Console.WriteLine($"Age: {user.GetAge()}");
Console.WriteLine($"Is Adult: {user.IsAdult()}");

Console.WriteLine();
Console.Write("Enter a text to manipulate: ");
string text = Console.ReadLine() ?? string.Empty;

Console.WriteLine($"Uppercase: {StringUtilities.ConvertToUpperCase(text)}");
Console.WriteLine($"Reversed: {StringUtilities.ReverseString(text)}");
Console.WriteLine($"Character count: {StringUtilities.CountCharacters(text)}");
