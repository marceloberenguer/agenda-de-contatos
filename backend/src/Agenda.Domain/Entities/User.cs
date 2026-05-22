namespace Agenda.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? PasswordHash { get; private set; }
    public string? ExternalProvider { get; private set; }
    public string? ExternalId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsActive { get; private set; }

    protected User() { }

    public User(string username, string email, string passwordHash)
    {
        Id = Guid.NewGuid();
        Username = username.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    public static User CreateFromSocial(string username, string email, string provider, string externalId)
        => new()
        {
            Id = Guid.NewGuid(),
            Username = username.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            ExternalProvider = provider.ToLowerInvariant(),
            ExternalId = externalId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
        };

    public void LinkExternal(string provider, string externalId)
    {
        ExternalProvider = provider.ToLowerInvariant();
        ExternalId = externalId;
    }

    public void UpdatePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
    }
}
