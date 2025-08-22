using Agenda.Domain.Commands;
using Agenda.Domain.Entities;
using AutoMapper;

namespace Agenda.Mappings;

public class ContatoProfile : Profile
{
    public ContatoProfile()
    {
        CreateMap<CreateContatoCommand, Contato>();
        CreateMap<UpdateContatoCommand, Contato>();
    }
}
