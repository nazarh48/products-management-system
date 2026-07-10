using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Products.Application.Auth;
using Products.Application.Interfaces;
using Products.Domain.Entities;

namespace Products.UnitTests.Auth;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_Returns_Token_For_Valid_Credentials()
    {
        var user = new ApplicationUser(Guid.NewGuid(), "Jane Doe", "admin@products.local", "hash", "Administrator", "JD", DateTime.UtcNow);
        var users = Substitute.For<IUserRepository>();
        var passwords = Substitute.For<IPasswordService>();
        var tokens = Substitute.For<IJwtTokenService>();
        users.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        passwords.VerifyPassword(user, "Admin123!").Returns(true);
        tokens.CreateToken(user).Returns(("token", DateTime.UtcNow.AddHours(1)));
        var service = new AuthService(users, passwords, tokens, new LoginRequestValidator(), NullLogger<AuthService>.Instance);

        var response = await service.LoginAsync(new LoginRequest(user.Email, "Admin123!"), CancellationToken.None);

        response.AccessToken.Should().Be("token");
        response.User.Email.Should().Be(user.Email);
    }

    [Fact]
    public async Task LoginAsync_Throws_For_Invalid_Credentials()
    {
        var users = Substitute.For<IUserRepository>();
        users.GetByEmailAsync("admin@products.local", Arg.Any<CancellationToken>()).Returns((ApplicationUser?)null);
        var service = new AuthService(
            users,
            Substitute.For<IPasswordService>(),
            Substitute.For<IJwtTokenService>(),
            new LoginRequestValidator(),
            NullLogger<AuthService>.Instance);

        var act = () => service.LoginAsync(new LoginRequest("admin@products.local", "wrong"), CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
