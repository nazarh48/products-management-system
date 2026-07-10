namespace Products.Domain.Entities;

public sealed class ApplicationUser
{
    private ApplicationUser()
    {
        FullName = string.Empty;
        Email = string.Empty;
        PasswordHash = string.Empty;
        Role = string.Empty;
        AvatarInitials = string.Empty;
    }

    public ApplicationUser(Guid id, string fullName, string email, string passwordHash, string role, string avatarInitials, DateTime createdAtUtc)
    {
        Id = id;
        FullName = fullName.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        Role = role.Trim();
        AvatarInitials = avatarInitials.Trim().ToUpperInvariant();
        CreatedAtUtc = DateTime.SpecifyKind(createdAtUtc, DateTimeKind.Utc);
    }

    public Guid Id { get; private set; }

    public string FullName { get; private set; }

    public string Email { get; private set; }

    public string PasswordHash { get; private set; }

    public string Role { get; private set; }

    public string AvatarInitials { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
}
