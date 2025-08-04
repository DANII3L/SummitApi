namespace User.Api.Core;

public class GetUserBusiness
{
    public string Process(string? username) => Database.Instance.GetJson(username);
}