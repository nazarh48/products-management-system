using Products.Domain.Entities;

namespace Products.Application.Interfaces;

public interface IPasswordService
{
    bool VerifyPassword(ApplicationUser user, string password);

    string HashPassword(ApplicationUser user, string password);
}
