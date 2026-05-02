using apipos.Application.Models;

namespace apipos.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResult?> LoginAsync(string email, string password);

    Task<AuthResult?> RefreshAsync(string refreshToken);

    Task<bool> LogoutAsync(string refreshToken);
}
