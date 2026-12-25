
using InsuranceAI.Application.DTOs.Auth;

namespace InsuranceAI.Application.Interfaces;

public interface IAuthService
{
    Task RegisterAsync(RegisterUserRequest request);

    Task LoginAsync(LoginRequest request);

    Task LogoutAsync();
}
