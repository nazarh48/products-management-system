using Microsoft.AspNetCore.Identity;
using Products.Application.Interfaces;
using Products.Domain.Entities;

namespace Products.Infrastructure.Auth;

public sealed class PasswordService : IPasswordService
{
    private readonly PasswordHasher<ApplicationUser> _passwordHasher = new();

    public bool VerifyPassword(ApplicationUser user, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }

    public string HashPassword(ApplicationUser user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }
}
