using Agenda.Domain.Interfaces;
using Agenda.Infrastructure.Data.Context;

namespace Agenda.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AgendaDbContext _context;

    public UnitOfWork(AgendaDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();
}
