using System.Text.Json;
namespace User.Api.Core;

public class MemoryDatabase : Database
{
    private readonly List<User> UsersList = new();

    public override void ExecuteNonQuery(User user)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));

        var userExists = UsersList.Any(u => u.Username == user.Username);

        if (userExists)
            throw new InvalidOperationException($"User with username {user.Username} already exists.");

        UsersList.Add(user);
    }

    public override string GetJson(string? username)
    {
        return UsersListToJson(username);
    }

    private string UsersListToJson(string? username)
    {
        // Validate the username parameter
        var body = string.IsNullOrEmpty(username) ? UsersList : UsersList.Where(u => u.Username.Equals(username));

        return JsonSerializer.Serialize(body);
    }
}