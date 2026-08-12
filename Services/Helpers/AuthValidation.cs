using System.Text.RegularExpressions;

namespace organization_app_starter_maui.Services.Helpers;

/// <summary>Ports `src/utils/authValidation.ts`.</summary>
public static class AuthValidation
{
    public const int MinNameLength = 2;
    public const int MaxNameLength = 50;
    public const int MinEmailLength = 5;
    public const int MaxEmailLength = 100;
    public const int MinPasswordLength = 6;
    public const int MaxPasswordLength = 20;

    private static readonly Regex EmailRegex = new(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.Compiled);

    public static string? ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Name is required";
        var trimmed = name.Trim();
        if (trimmed.Length < MinNameLength)
            return $"Name must be at least {MinNameLength} characters";
        if (trimmed.Length > MaxNameLength)
            return $"Name must be at most {MaxNameLength} characters";
        return null;
    }

    public static string? ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return "Email is required";
        var trimmed = email.Trim();
        if (trimmed.Length < MinEmailLength)
            return "Enter a valid email address";
        if (trimmed.Length > MaxEmailLength)
            return $"Email must be at most {MaxEmailLength} characters";
        if (!EmailRegex.IsMatch(trimmed))
            return "Enter a valid email address";
        return null;
    }

    public static string? ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password))
            return "Password is required";
        if (password.Length < MinPasswordLength)
            return $"Password must be at least {MinPasswordLength} characters";
        if (password.Length > MaxPasswordLength)
            return $"Password must be at most {MaxPasswordLength} characters";
        return null;
    }

    public static string? ValidateConfirmPassword(string password, string confirmPassword)
    {
        if (string.IsNullOrEmpty(confirmPassword))
            return "Please confirm your password";
        if (password != confirmPassword)
            return "Passwords do not match";
        return null;
    }
}
