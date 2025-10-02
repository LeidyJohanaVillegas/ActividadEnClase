using ActividadEnClase.Api.Controllers;
using ActividadEnClase.Api.DTOs.Companies;
using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Application.Companies;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ActividadEnClase.Api.Controllers;

public class CompaniesController : BaseApiController
{
    private readonly IMediator _mediator;
    private readonly ICompanyRepository _companyRepository;
    private readonly IMapper _mapper;

    public CompaniesController(IMediator mediator, ICompanyRepository companyRepository, IMapper mapper)
    {
        _mediator = mediator;
        _companyRepository = companyRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompanies(CancellationToken cancellationToken = default)
    {
        var companies = await _companyRepository.GetAllAsync(cancellationToken);
        var companyDtos = _mapper.Map<IEnumerable<CompanyDto>>(companies);
        return Ok(companyDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CompanyDto>> GetCompany(int id, CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdAsync(id, cancellationToken);
        if (company == null)
        {
            return NotFound();
        }

        var companyDto = _mapper.Map<CompanyDto>(company);
        return Ok(companyDto);
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreateCompany(CreateCompanyDto createCompanyDto, CancellationToken cancellationToken = default)
    {
        var command = new CreateCompanyCommand(
            createCompanyDto.Name,
            createCompanyDto.Niu,
            createCompanyDto.Address,
            createCompanyDto.CityId,
            createCompanyDto.Email
        );

        var companyId = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetCompany), new { id = companyId }, companyId);
    }
}
