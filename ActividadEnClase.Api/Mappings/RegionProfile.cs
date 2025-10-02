using ActividadEnClase.Api.DTOs.Regions;
using ActividadEnClase.Domain.Entities;
using AutoMapper;

namespace ActividadEnClase.Api.Mappings;

public class RegionProfile : Profile
{
    public RegionProfile()
    {
        CreateMap<Region, RegionDto>()
            .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Country.Name))
            .ForMember(dest => dest.CitiesCount, opt => opt.MapFrom(src => src.Cities.Count));

        CreateMap<CreateRegionDto, Region>();
        CreateMap<UpdateRegionDto, Region>();
    }
}
