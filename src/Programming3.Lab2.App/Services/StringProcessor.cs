using Programming3.Lab2.App.Models;

namespace Programming3.Lab2.App.Services;

/// <summary>
/// Provides advanced string operations using ManagedString.
/// </summary>
public class StringProcessor
{
    private readonly ManagedString managedString;

    public StringProcessor(ManagedString managedString)
    {
        this.managedString = managedString;
    }

    public string SplitAndJoin()
    {
        char[] characters = managedString.Value.ToCharArray();
        return string.Join("", characters);
    }

    public string GetSubstring(int startIndex, int length)
    {
        return managedString.Value.Substring(startIndex, length);
    }

    public bool CompareIgnoreCase(string other)
    {
        return string.Equals(
            managedString.Value,
            other,
            StringComparison.OrdinalIgnoreCase
        );
    }

    public bool ContainsSubstring(string substring)
    {
        return managedString.Value.Contains(
            substring,
            StringComparison.OrdinalIgnoreCase
        );
    }
}
