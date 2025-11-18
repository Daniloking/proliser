// Services/IAuthService.cs

using System.Threading.Tasks;

namespace proliser.Services // Asegúrate de usar tu namespace correcto
{
    public interface IAuthService
    {
        string GenerateToken(string username);
        bool ValidateUser(string? username, string? password);
    }
}