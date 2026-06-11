using AutoMapper;
using VetBook.CadastroContext.Application.DTOs;
using VetBook.CadastroContext.Domain.Entities;

namespace VetBook.CadastroContext.Application.Mappings;

public class CadastroMappingProfile : Profile
{
    public CadastroMappingProfile()
    {
        CreateMap<Dono, DonoResponse>()
            .ForMember(d => d.Cpf, o => o.MapFrom(s => s.CpfValor))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.EmailValor))
            .ForMember(d => d.Pets, o => o.MapFrom(s => s.Pets));

        CreateMap<Pet, PetResumoResponse>();

        CreateMap<Pet, PetResponse>()
            .ForMember(d => d.Sexo, o => o.MapFrom(s => s.Sexo.ToString()))
            .ForMember(d => d.NomeDono, o => o.MapFrom(s => s.Dono != null ? s.Dono.Nome : null));
    }
}
