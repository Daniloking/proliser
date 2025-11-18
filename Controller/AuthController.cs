using Microsoft.AspNetCore.Mvc;
using proliser.Models.DTOs;
using proliser.Services;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService; // Asume un servicio para validar credenciales

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto model)
    {
        // 1. Validar credenciales (en el servicio)
        if (!_authService.ValidateUser(model.Username, model.Password))
        {
            return Unauthorized("Credenciales inválidas.");
        }

        // 2. Generar el token
        var token = _authService.GenerateToken(model.Username);

        // 3. Devolver el token
        return Ok(new { token });
    }
}