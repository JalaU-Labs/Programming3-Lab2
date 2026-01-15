namespace Programming3.Lab2.App.Services;

/// <summary>
/// Provides utility methods for string manipulation.
/// </summary>
public static class StringUtilities
{
    public static string ConvertToUpperCase(string input)
    {
        return input.ToUpper();
    }

    public static string ReverseString(string input)
    {
        char[] characters = input.ToCharArray();
        Array.Reverse(characters);
        return new string(characters);
    }

    public static int CountCharacters(string input)
    {
        return input.Length;
    }
}
