using ActividadEnClase.Api.Controllers;
using ActividadEnClase.Api.DTOs.Cities;
using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Domain.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace ActividadEnClase.Api.Controllers;

public class CitiesController : BaseApiController
{
    private readonly ICityRepository _cityRepository;
    private readonly IMapper _mapper;

    public CitiesController(ICityRepository cityRepository, IMapper mapper)
    {
        _cityRepository = cityRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CityDto>>> GetCities(CancellationToken cancellationToken = default)
    {
        var cities = await _cityRepository.GetAllAsync(cancellationToken);
        var cityDtos = _mapper.Map<IEnumerable<CityDto>>(cities);
        return Ok(cityDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CityDto>> GetCity(int id, CancellationToken cancellationToken = default)
    {
        var city = await _cityRepository.GetByIdAsync(id, cancellationToken);
        if (city == null)
        {
            return NotFound();
        }

        var cityDto = _mapper.Map<CityDto>(city);
        return Ok(cityDto);
    }

    [HttpGet("region/{regionId}")]
    public async Task<ActionResult<IEnumerable<CityDto>>> GetCitiesByRegion(int regionId, CancellationToken cancellationToken = default)
    {
        var cities = await _cityRepository.GetByRegionIdAsync(regionId, cancellationToken);
        var cityDtos = _mapper.Map<IEnumerable<CityDto>>(cities);
        return Ok(cityDtos);
    }

    [HttpPost]
    public async Task<ActionResult<CityDto>> CreateCity(CreateCityDto createCityDto, CancellationToken cancellationToken = default)
    {
        var city = _mapper.Map<City>(createCityDto);
        var createdCity = await _cityRepository.AddAsync(city, cancellationToken);
        var cityDto = _mapper.Map<CityDto>(createdCity);
        return CreatedAtAction(nameof(GetCity), new { id = createdCity.Id }, cityDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CityDto>> UpdateCity(int id, UpdateCityDto updateCityDto, CancellationToken cancellationToken = default)
    {
        var existingCity = await _cityRepository.GetByIdAsync(id, cancellationToken);
        if (existingCity == null)
        {
            return NotFound();
        }

        _mapper.Map(updateCityDto, existingCity);
        var updatedCity = await _cityRepository.UpdateAsync(existingCity, cancellationToken);
        var cityDto = _mapper.Map<CityDto>(updatedCity);
        return Ok(cityDto);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCity(int id, CancellationToken cancellationToken = default)
    {
        var city = await _cityRepository.GetByIdAsync(id, cancellationToken);
        if (city == null)
        {
            return NotFound();
        }

        await _cityRepository.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
