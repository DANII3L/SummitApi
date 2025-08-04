namespace User.Api.Core;

public abstract class Database
{
    public static Database _Instance { get; set; }
    public abstract void ExecuteNonQuery(User user);
    public abstract string GetJson(string? username);

    public Database()
    {
        _Instance = this;
    }

    public static Database Instance
    {
        get
        {
            if (_Instance == null)
                throw new InvalidOperationException("Database instance is not initialized.");

            return _Instance;
        }
    }
}