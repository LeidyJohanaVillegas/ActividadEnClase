using ActividadEnClase.Api.DTOs.Cities;
using ActividadEnClase.Domain.Entities;
using AutoMapper;

namespace ActividadEnClase.Api.Mappings;

public class CityProfile : Profile
{
    public CityProfile()
    {
        CreateMap<City, CityDto>()
            .ForMember(dest => dest.RegionName, opt => opt.MapFrom(src => src.Region.Name))
            .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Region.Country.Name));

        CreateMap<CreateCityDto, City>();
        CreateMap<UpdateCityDto, City>();
    }
}
