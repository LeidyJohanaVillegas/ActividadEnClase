using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Infrastructure.Persistence;
using ActividadEnClase.Infrastructure.Persistence.Repositories;
using ActividadEnClase.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace ActividadEnClase.Api.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IBranchRepository, BranchRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IRegionRepository, RegionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ActividadEnClase.Application.Companies.CreateCompanyHandler).Assembly));

        // AutoMapper
        services.AddAutoMapper(typeof(ActividadEnClase.Api.Mappings.CompanyProfile));
        services.AddAutoMapper(typeof(ActividadEnClase.Api.Mappings.BranchProfile));
        services.AddAutoMapper(typeof(ActividadEnClase.Api.Mappings.CityProfile));
        services.AddAutoMapper(typeof(ActividadEnClase.Api.Mappings.CountryProfile));
        services.AddAutoMapper(typeof(ActividadEnClase.Api.Mappings.RegionProfile));

        return services;
    }
}
