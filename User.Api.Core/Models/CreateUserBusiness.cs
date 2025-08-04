using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace User.Api.Core;

public class CreateUserBusiness
{
    public async Task<User?> Process()
    {
        var response = await new HttpClient().GetStringAsync("https://randomuser.me/api/");
        var jsonDoc = JsonDocument.Parse(response);

        var userInfo = jsonDoc.RootElement.GetProperty("results")[0];

        var username = userInfo.GetProperty("login").GetProperty("username").GetString();
        var password = userInfo.GetProperty("login").GetProperty("sha256").GetString();
        var email = userInfo.GetProperty("email").GetString();
        var firstName = userInfo.GetProperty("name").GetProperty("first").GetString();
        var lastName = userInfo.GetProperty("name").GetProperty("last").GetString();

        return new User
        {
            Username = username,
            Password = password,
            Email = email,
            FirstName = firstName,
            LastName = lastName
        };
    }
}