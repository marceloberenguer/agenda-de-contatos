namespace Agenda.Domain.Entities;

public class Contact
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? LastName { get; private set; }
    public string? Email { get; private set; }
    public string Phone { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public bool IsActive { get; private set; }

    protected Contact() { }

    public Contact(string name, string? lastName, string phone, string? email = null)
    {
        Id = Guid.NewGuid();
        Name = name.Trim();
        LastName = lastName?.Trim();
        Phone = phone.Trim();
        Email = email?.Trim();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    public void Update(string name, string? lastName, string phone, string? email = null)
    {
        Name = name.Trim();
        LastName = lastName?.Trim();
        Phone = phone.Trim();
        Email = email?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
