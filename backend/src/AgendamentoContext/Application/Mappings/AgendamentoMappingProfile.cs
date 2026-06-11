using AutoMapper;
using VetBook.AgendamentoContext.Application.DTOs;
using VetBook.AgendamentoContext.Domain.Entities;

namespace VetBook.AgendamentoContext.Application.Mappings;

public class AgendamentoMappingProfile : Profile
{
    public AgendamentoMappingProfile()
    {
        CreateMap<Consulta, ConsultaResponse>()
            .ForMember(d => d.StatusConsulta, o => o.MapFrom(s => s.StatusConsulta.ToString()))
            .ForMember(d => d.NomePet, o => o.Ignore())
            .ForMember(d => d.NomeVeterinario, o => o.Ignore());
    }
}
