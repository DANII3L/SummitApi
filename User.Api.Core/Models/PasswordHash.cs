using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace User.Api.Core;

/// <summary>
/// Clase para manejar el hash de contraseñas.
/// </summary>
public class PasswordHash
{
    public string Generate(User user)
    {
        if (user is null || string.IsNullOrEmpty(user.Password) || string.IsNullOrEmpty(user.Username))
            throw new ArgumentNullException(nameof(user), "El usuario no puede ser nulo o sus valores requeridos.");

        // Generate password hash
        return HashPassword(user.Username, user.Password);
    }

    private string HashPassword(string username, string password) =>
        // Hash the password with the salt
        Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: $"{password}{username}",
            salt: new byte[128 / 8],
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 10000,
            numBytesRequested: 256 / 8));

    public ServiceState Validate(string password, string username, string hash) =>
        HashPassword(username, password) == hash ? ServiceState.Accepted : ServiceState.Rejected;
}