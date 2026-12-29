namespace Coursework.Services;

public record UserAccount(string Username, string Password);

public class AuthService
{
    // Temporary in-memory user list for prototyping.
    // Replace with hashed persistent storage before production use.
    private readonly List<UserAccount> _users = new()
    {
        new UserAccount("Sammy", "Sammy")
    };

    public IReadOnlyList<UserAccount> Users => _users;

    public UserAccount? CurrentUser { get; private set; }

    public (bool Success, string? Error) Login(string username, string password)
    {
        var trimmedUsername = username?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(trimmedUsername))
            return (false, "Please enter your username.");

        if (string.IsNullOrEmpty(password))
            return (false, "Please enter your password.");

        var account = _users.FirstOrDefault(u =>
            string.Equals(u.Username, trimmedUsername, StringComparison.OrdinalIgnoreCase));

        if (account is null || !string.Equals(account.Password, password, StringComparison.Ordinal))
            return (false, "Invalid username or password. Please try again.");

        CurrentUser = account;
        return (true, null);
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}
