using Agenda.Application.DTOs;
using Agenda.Domain.Entities;
using AutoMapper;

namespace Agenda.Application.Mappings;

public class ContactProfile : Profile
{
    public ContactProfile()
    {
        CreateMap<Contact, ContactDto>();
    }
}
