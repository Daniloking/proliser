// Services/AuthService.cs

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore; // Necesario para FirstOrDefault
using proliser.Models; 
using Microsoft.Extensions.Configuration; // Necesario para IConfiguration

namespace proliser.Services // Asegúrate de usar tu namespace correcto
{
    // Esta es la clase de implementación real que el DI resolverá.
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly ProliserDbContext _proliserDbContext;

        public AuthService(IConfiguration configuration, ProliserDbContext proliserDbContext)
        {
            _configuration = configuration;
            _proliserDbContext = proliserDbContext;
        }

        public string GenerateToken(string username)
        {
            var Key = _configuration["Jwt:Key"];
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Se busca el empleado para obtener información adicional si es necesario
            // Aunque para este ejemplo solo usamos el username
            
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30), 
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public bool ValidateUser(string? username, string? password)
        {
            // Usamos la expresión lambda correcta para la comparación
            TEmpleado Empleado = _proliserDbContext.TEmpleados
                // NOTA: Revisa si el campo de la contraseña en tu modelo es 'EmClave' o 'EmPassword'
                .FirstOrDefault(f => f.EmPassword == password && f.EmUsuario == username);
            
            // La validación simple está bien, pero mejor usar la sintaxis directa:
            //return Empleado != null;
             return Empleado == null ? false : true; // Tu sintaxis original
        }
    }
}