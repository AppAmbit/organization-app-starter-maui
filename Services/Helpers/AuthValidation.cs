using System.Text.RegularExpressions;

namespace organization_app_starter_maui.Services.Helpers;

/// <summary>Ports `src/utils/authValidation.ts`.</summary>
public static class AuthValidation
{
    public const int MinPasswordLength = 6;

    private static readonly Regex EmailRegex = new(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.Compiled);

    public static string? ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Name is required";
        return null;
    }

    public static string? ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return "Email is required";
        if (!EmailRegex.IsMatch(email.Trim()))
            return "Enter a valid email address";
        return null;
    }

    public static string? ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password))
            return "Password is required";
        if (password.Length < MinPasswordLength)
            return $"Password must be at least {MinPasswordLength} characters";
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
