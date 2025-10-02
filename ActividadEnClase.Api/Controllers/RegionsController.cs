using ActividadEnClase.Api.Controllers;
using ActividadEnClase.Api.DTOs.Regions;
using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Domain.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace ActividadEnClase.Api.Controllers;

public class RegionsController : BaseApiController
{
    private readonly IRegionRepository _regionRepository;
    private readonly IMapper _mapper;

    public RegionsController(IRegionRepository regionRepository, IMapper mapper)
    {
        _regionRepository = regionRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RegionDto>>> GetRegions(CancellationToken cancellationToken = default)
    {
        var regions = await _regionRepository.GetAllAsync(cancellationToken);
        var regionDtos = _mapper.Map<IEnumerable<RegionDto>>(regions);
        return Ok(regionDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RegionDto>> GetRegion(int id, CancellationToken cancellationToken = default)
    {
        var region = await _regionRepository.GetByIdAsync(id, cancellationToken);
        if (region == null)
        {
            return NotFound();
        }

        var regionDto = _mapper.Map<RegionDto>(region);
        return Ok(regionDto);
    }

    [HttpGet("country/{countryId}")]
    public async Task<ActionResult<IEnumerable<RegionDto>>> GetRegionsByCountry(int countryId, CancellationToken cancellationToken = default)
    {
        var regions = await _regionRepository.GetByCountryIdAsync(countryId, cancellationToken);
        var regionDtos = _mapper.Map<IEnumerable<RegionDto>>(regions);
        return Ok(regionDtos);
    }

    [HttpPost]
    public async Task<ActionResult<RegionDto>> CreateRegion(CreateRegionDto createRegionDto, CancellationToken cancellationToken = default)
    {
        var region = _mapper.Map<Region>(createRegionDto);
        var createdRegion = await _regionRepository.AddAsync(region, cancellationToken);
        var regionDto = _mapper.Map<RegionDto>(createdRegion);
        return CreatedAtAction(nameof(GetRegion), new { id = createdRegion.Id }, regionDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RegionDto>> UpdateRegion(int id, UpdateRegionDto updateRegionDto, CancellationToken cancellationToken = default)
    {
        var existingRegion = await _regionRepository.GetByIdAsync(id, cancellationToken);
        if (existingRegion == null)
        {
            return NotFound();
        }

        _mapper.Map(updateRegionDto, existingRegion);
        var updatedRegion = await _regionRepository.UpdateAsync(existingRegion, cancellationToken);
        var regionDto = _mapper.Map<RegionDto>(updatedRegion);
        return Ok(regionDto);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteRegion(int id, CancellationToken cancellationToken = default)
    {
        var region = await _regionRepository.GetByIdAsync(id, cancellationToken);
        if (region == null)
        {
            return NotFound();
        }

        await _regionRepository.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
