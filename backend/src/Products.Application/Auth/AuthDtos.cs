namespace Products.Application.Auth;

public sealed record LoginRequest(string Email, string Password);

public sealed record UserDto(Guid Id, string FullName, string Email, string Role, string AvatarInitials);

public sealed record AuthResponse(string AccessToken, DateTime ExpiresAtUtc, UserDto User);
