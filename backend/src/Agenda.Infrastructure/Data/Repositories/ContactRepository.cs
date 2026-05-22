using Agenda.Domain.Entities;
using Agenda.Domain.Interfaces;
using Agenda.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Data.Repositories;

public class ContactRepository : IContactRepository
{
    private readonly AgendaDbContext _context;

    public ContactRepository(AgendaDbContext context)
    {
        _context = context;
    }

    public async Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IEnumerable<Contact>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Contacts
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

    public async Task<bool> ExistsByNameAsync(string name, string? lastName, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var trimmedName = name.Trim();
        var trimmedLast = lastName?.Trim();
        return await _context.Contacts.AnyAsync(
            c => c.Name == trimmedName
              && c.LastName == trimmedLast
              && (excludeId == null || c.Id != excludeId),
            cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
        => await _context.Contacts.AnyAsync(
            c => c.Email == email.Trim() && (excludeId == null || c.Id != excludeId),
            cancellationToken);

    public async Task<bool> ExistsByPhoneAsync(string phone, Guid? excludeId = null, CancellationToken cancellationToken = default)
        => await _context.Contacts.AnyAsync(
            c => c.Phone == phone.Trim() && (excludeId == null || c.Id != excludeId),
            cancellationToken);

    public async Task AddAsync(Contact contact, CancellationToken cancellationToken = default)
        => await _context.Contacts.AddAsync(contact, cancellationToken);

    public void Update(Contact contact)
        => _context.Contacts.Update(contact);

    public void Remove(Contact contact)
        => _context.Contacts.Remove(contact);
}
