namespace Programming3.Lab2.App.Models;

/// <summary>
/// Represents a user profile with basic personal information.
/// Demonstrates encapsulation, constructors and access modifiers.
/// </summary>
public class UserProfile
{
    private string firstName;
    private string lastName;
    private int age;

    public UserProfile(string firstName, string lastName, int age)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.age = age;
    }

    public string GetFullName()
    {
        return $"{firstName} {lastName}";
    }

    public int GetAge()
    {
        return age;
    }

    public bool IsAdult()
    {
        return age >= 18;
    }
}
