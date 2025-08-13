using AutoMapper;
using IndemnitySystem.Application.Features.RegistryEntries.Dtos;
using IndemnitySystem.Core.Entities;

namespace IndemnitySystem.Application.Features.RegistryEntries;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RegistryEntry, RegistryEntryDto>();
    }
}
