using Agenda.Domain.Entities;

namespace Agenda.Application.Interfaces;

public interface IJwtService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
