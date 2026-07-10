using FluentValidation;
using Microsoft.Extensions.Logging;
using Products.Application.Interfaces;
using Products.Domain.Exceptions;

namespace Products.Application.Auth;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordService passwordService,
    IJwtTokenService jwtTokenService,
    IValidator<LoginRequest> validator,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null || !passwordService.VerifyPassword(user, request.Password))
        {
            logger.LogWarning("Authentication failed for email {Email}", normalizedEmail);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var token = jwtTokenService.CreateToken(user);

        return new AuthResponse(
            token.Token,
            token.ExpiresAtUtc,
            new UserDto(user.Id, user.FullName, user.Email, user.Role, user.AvatarInitials));
    }
}
