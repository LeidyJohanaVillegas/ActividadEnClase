using ActividadEnClase.Api.DTOs.Countries;
using ActividadEnClase.Domain.Entities;
using AutoMapper;

namespace ActividadEnClase.Api.Mappings;

public class CountryProfile : Profile
{
    public CountryProfile()
    {
        CreateMap<Country, CountryDto>()
            .ForMember(dest => dest.RegionsCount, opt => opt.MapFrom(src => src.Regions.Count));

        CreateMap<CreateCountryDto, Country>();
        CreateMap<UpdateCountryDto, Country>();
    }
}
