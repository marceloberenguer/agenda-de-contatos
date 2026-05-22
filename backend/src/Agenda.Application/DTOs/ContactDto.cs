namespace Agenda.Application.DTOs;

public record ContactDto(
    Guid Id,
    string Name,
    string? LastName,
    string? Email,
    string Phone,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
