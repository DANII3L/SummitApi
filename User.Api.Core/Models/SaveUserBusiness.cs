namespace User.Api.Core;

public class SaveUserBusiness
{
    private readonly User _user;

    public SaveUserBusiness(User user)
    {
        _user = user;
    }

    public Tuple<(ServiceState serviceState, string message)> Process()
    {
        try
        {
            // Generar el hash de la contraseña
            _user.Password = new PasswordHash().Generate(_user);

            // Guardar el usuario con la contraseña hasheada
            Database.Instance.ExecuteNonQuery(_user);

            return Tuple.Create((ServiceState.Accepted, "Usuario guardado exitosamente."));
        }
        catch (Exception ex)
        {
            return Tuple.Create((ServiceState.Rejected, $"Error al guardar el usuario: {ex.Message}"));
        }
    }
}