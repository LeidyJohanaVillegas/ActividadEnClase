using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Domain.Entities;
using MediatR;

namespace ActividadEnClase.Application.Companies;

public class CreateCompanyHandler : IRequestHandler<CreateCompanyCommand, int>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCompanyHandler(ICompanyRepository companyRepository, IUnitOfWork unitOfWork)
    {
        _companyRepository = companyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = new Company
        {
            Name = request.Name,
            Niu = request.Niu,
            Address = request.Address,
            CityId = request.CityId,
            Email = request.Email
        };

        var createdCompany = await _companyRepository.AddAsync(company, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return createdCompany.Id;
    }
}
