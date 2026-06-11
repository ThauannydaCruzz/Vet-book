using AutoMapper;
using VetBook.VeterinarioContext.Application.DTOs;
using VetBook.VeterinarioContext.Domain.Entities;

namespace VetBook.VeterinarioContext.Application.Mappings;

public class VeterinarioMappingProfile : Profile
{
    public VeterinarioMappingProfile()
    {
        CreateMap<Veterinario, VeterinarioResponse>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.EmailValor))
            .ForMember(d => d.ClinicaId, o => o.MapFrom(s => s.ClinicaId))
            .ForMember(d => d.ClinicaNome, o => o.MapFrom(s => s.Clinica != null ? s.Clinica.Nome : null));
    }
}
