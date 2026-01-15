namespace Programming3.Lab2.App.Models;

/// <summary>
/// Represents a managed string with basic operations.
/// Demonstrates encapsulation, constructors and destructors.
/// </summary>
public class ManagedString
{
    private string value;

    public string Value
    {
        get { return value; }
        set { this.value = value; }
    }

    public ManagedString(string value)
    {
        this.value = value;
    }

    ~ManagedString()
    {
        // Destructor included for academic purposes
    }

    public int GetLength()
    {
        return value.Length;
    }

    public string ToUpperCase()
    {
        return value.ToUpper();
    }
}
