namespace User.Api.Core;

/// <summary>
/// Clase principal del usuario.
/// </summary>
public class User
{
    /// <summary>
    /// Obtiene y recupera valor FirstName.
    /// </summary>
    public string FirstName { get; set; }
    /// <summary>
    /// Obtiene y recupera valor LastName.
    /// </summary>
    public string LastName { get; set; }
    /// <summary>
    /// Obtiene y recupera valor Email.
    /// </summary>
    public string Email { get; set; }
    /// <summary>
    /// Obtiene y recupera valor Username.
    /// </summary>
    public string Username { get; set; }
    /// <summary>
    /// Obtiene y recupera valor Password.
    /// </summary>
    public string Password { get; set; }
    /// <summary>
    /// Obtiene y recupera valor Birthday.
    /// </summary>
    public DateTime Birthday { get; set; }
}
