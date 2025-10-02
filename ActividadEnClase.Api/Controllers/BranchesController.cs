using ActividadEnClase.Api.Controllers;
using ActividadEnClase.Api.DTOs.Branches;
using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Domain.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace ActividadEnClase.Api.Controllers;

public class BranchesController : BaseApiController
{
    private readonly IBranchRepository _branchRepository;
    private readonly IMapper _mapper;

    public BranchesController(IBranchRepository branchRepository, IMapper mapper)
    {
        _branchRepository = branchRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BranchDto>>> GetBranches(CancellationToken cancellationToken = default)
    {
        var branches = await _branchRepository.GetAllAsync(cancellationToken);
        var branchDtos = _mapper.Map<IEnumerable<BranchDto>>(branches);
        return Ok(branchDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BranchDto>> GetBranch(int id, CancellationToken cancellationToken = default)
    {
        var branch = await _branchRepository.GetByIdAsync(id, cancellationToken);
        if (branch == null)
        {
            return NotFound();
        }

        var branchDto = _mapper.Map<BranchDto>(branch);
        return Ok(branchDto);
    }

    [HttpGet("company/{companyId}")]
    public async Task<ActionResult<IEnumerable<BranchDto>>> GetBranchesByCompany(int companyId, CancellationToken cancellationToken = default)
    {
        var branches = await _branchRepository.GetByCompanyIdAsync(companyId, cancellationToken);
        var branchDtos = _mapper.Map<IEnumerable<BranchDto>>(branches);
        return Ok(branchDtos);
    }

    [HttpPost]
    public async Task<ActionResult<BranchDto>> CreateBranch(CreateBranchDto createBranchDto, CancellationToken cancellationToken = default)
    {
        var branch = _mapper.Map<Branch>(createBranchDto);
        var createdBranch = await _branchRepository.AddAsync(branch, cancellationToken);
        var branchDto = _mapper.Map<BranchDto>(createdBranch);
        return CreatedAtAction(nameof(GetBranch), new { id = createdBranch.Id }, branchDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BranchDto>> UpdateBranch(int id, UpdateBranchDto updateBranchDto, CancellationToken cancellationToken = default)
    {
        var existingBranch = await _branchRepository.GetByIdAsync(id, cancellationToken);
        if (existingBranch == null)
        {
            return NotFound();
        }

        _mapper.Map(updateBranchDto, existingBranch);
        var updatedBranch = await _branchRepository.UpdateAsync(existingBranch, cancellationToken);
        var branchDto = _mapper.Map<BranchDto>(updatedBranch);
        return Ok(branchDto);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBranch(int id, CancellationToken cancellationToken = default)
    {
        var branch = await _branchRepository.GetByIdAsync(id, cancellationToken);
        if (branch == null)
        {
            return NotFound();
        }

        await _branchRepository.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
