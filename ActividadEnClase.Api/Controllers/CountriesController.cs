using ActividadEnClase.Api.Controllers;
using ActividadEnClase.Api.DTOs.Countries;
using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Domain.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace ActividadEnClase.Api.Controllers;

public class CountriesController : BaseApiController
{
    private readonly ICountryRepository _countryRepository;
    private readonly IMapper _mapper;

    public CountriesController(ICountryRepository countryRepository, IMapper mapper)
    {
        _countryRepository = countryRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CountryDto>>> GetCountries(CancellationToken cancellationToken = default)
    {
        var countries = await _countryRepository.GetAllAsync(cancellationToken);
        var countryDtos = _mapper.Map<IEnumerable<CountryDto>>(countries);
        return Ok(countryDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CountryDto>> GetCountry(int id, CancellationToken cancellationToken = default)
    {
        var country = await _countryRepository.GetByIdAsync(id, cancellationToken);
        if (country == null)
        {
            return NotFound();
        }

        var countryDto = _mapper.Map<CountryDto>(country);
        return Ok(countryDto);
    }

    [HttpPost]
    public async Task<ActionResult<CountryDto>> CreateCountry(CreateCountryDto createCountryDto, CancellationToken cancellationToken = default)
    {
        var country = _mapper.Map<Country>(createCountryDto);
        var createdCountry = await _countryRepository.AddAsync(country, cancellationToken);
        var countryDto = _mapper.Map<CountryDto>(createdCountry);
        return CreatedAtAction(nameof(GetCountry), new { id = createdCountry.Id }, countryDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CountryDto>> UpdateCountry(int id, UpdateCountryDto updateCountryDto, CancellationToken cancellationToken = default)
    {
        var existingCountry = await _countryRepository.GetByIdAsync(id, cancellationToken);
        if (existingCountry == null)
        {
            return NotFound();
        }

        _mapper.Map(updateCountryDto, existingCountry);
        var updatedCountry = await _countryRepository.UpdateAsync(existingCountry, cancellationToken);
        var countryDto = _mapper.Map<CountryDto>(updatedCountry);
        return Ok(countryDto);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCountry(int id, CancellationToken cancellationToken = default)
    {
        var country = await _countryRepository.GetByIdAsync(id, cancellationToken);
        if (country == null)
        {
            return NotFound();
        }

        await _countryRepository.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
