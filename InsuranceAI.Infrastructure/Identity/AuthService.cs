
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using InsuranceAI.Application.DTOs.Auth;
using InsuranceAI.Application.Interfaces;
using InsuranceAI.Domain.Entities;

namespace InsuranceAI.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    public async Task RegisterAsync(RegisterUserRequest request)
    {
        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserName = request.Email
        };

        var result = await _userManager.CreateAsync(
            user,
            request.Password
        );

        if (!result.Succeeded)
        {
            var errors = string.Join(
                ", ",
                result.Errors.Select(error => error.Description)
            );

            _logger.LogWarning(
                "User registration failed. Identity errors: {Errors}",
                errors);

            throw new InvalidOperationException(errors);
        }

        _logger.LogInformation(
            "User registered successfully. UserId: {UserId}",
            user.Id);
    }

    public async Task LoginAsync(LoginRequest request)
    {
        var result = await _signInManager.PasswordSignInAsync(
            request.Email,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: true
        );

        if (!result.Succeeded)
        {
            _logger.LogWarning(
                "Failed login attempt.");

            throw new UnauthorizedAccessException(
                "Invalid email or password."
            );
        }

        _logger.LogInformation(
            "User logged in successfully.");
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();

        _logger.LogInformation(
            "User logged out successfully.");
    }
}
