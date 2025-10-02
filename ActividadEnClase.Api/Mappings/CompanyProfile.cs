using ActividadEnClase.Api.DTOs.Companies;
using ActividadEnClase.Domain.Entities;
using AutoMapper;

namespace ActividadEnClase.Api.Mappings;

public class CompanyProfile : Profile
{
    public CompanyProfile()
    {
        CreateMap<Company, CompanyDto>()
            .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City.Name))
            .ForMember(dest => dest.RegionName, opt => opt.MapFrom(src => src.City.Region.Name))
            .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.City.Region.Country.Name));

        CreateMap<CreateCompanyDto, Company>();
        CreateMap<UpdateCompanyDto, Company>();
    }
}
