using AutoMapper;
using VetBook.VeterinarioContext.Application.DTOs;
using VetBook.VeterinarioContext.Domain.Entities;

namespace VetBook.VeterinarioContext.Application.Mappings;

public class ClinicaMappingProfile : Profile
{
    public ClinicaMappingProfile()
    {
        CreateMap<Clinica, ClinicaResponse>();
    }
}
