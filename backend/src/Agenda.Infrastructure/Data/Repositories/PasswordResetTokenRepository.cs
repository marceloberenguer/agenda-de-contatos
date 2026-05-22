using Agenda.Domain.Entities;
using Agenda.Domain.Interfaces;
using Agenda.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Data.Repositories;

public class PasswordResetTokenRepository : IPasswordResetTokenRepository
{
    private readonly AgendaDbContext _context;

    public PasswordResetTokenRepository(AgendaDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(PasswordResetToken token, CancellationToken cancellationToken = default)
        => await _context.PasswordResetTokens.AddAsync(token, cancellationToken);

    public async Task<PasswordResetToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
        => await _context.PasswordResetTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == token, cancellationToken);

    public void Update(PasswordResetToken token)
        => _context.PasswordResetTokens.Update(token);
}
