using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;
namespace User.Api.Core;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    [HttpGet("GetUsers")]
    public IActionResult GetUsers([FromQuery] string? username)
    {
        var json = new GetUserBusiness().Process(username);
        if (string.IsNullOrEmpty(json) || json == "[]")
            return NotFound(new { message = "Usuario no encontrado" });
        return Ok(json);
    }

    [HttpPost("SaveUser")]
    public IActionResult SaveUser([FromBody] User user)
    {
        var result = new SaveUserBusiness(user).Process();

        if (result.Item1.serviceState == ServiceState.Accepted)
            return Ok(new { message = "Usuario guardado correctamente" });

        return BadRequest(new { result.Item1.message });
    }

    [HttpPost("ValidateUser")]
    public IActionResult ValidateUser([FromBody] ValidateUserRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            return BadRequest(new { message = "Usuario y contraseña son requeridos" });

        var userJson = Database.Instance.GetJson(request.Username);

        if (string.IsNullOrEmpty(userJson) || userJson == "[]")
            return NotFound(new { message = "Usuario no existe" });

        var user = JsonSerializer.Deserialize<List<User>>(userJson).FirstOrDefault();

        if (user == null)
            return NotFound(new { message = "Usuario no existe" });

        var state = new PasswordHash().Validate(request.Password, request.Username, user.Password);

        if (state == ServiceState.Accepted)
            return Ok(new { message = "Usuario validado correctamente" });
        else
            return StatusCode(403, new { message = "Datos incorrectos" });
    }

    [HttpPost("GenerateUser")]
    public async Task<IActionResult> GenerateUser()
    {
        var createUserBusiness = new CreateUserBusiness();

        var user = await createUserBusiness.Process();
        if (user == null)
            return BadRequest(new { message = "No se pudo generar el usuario" });

        Database.Instance.ExecuteNonQuery(user);
            
        return Ok(user);
    }
}
