using MediatR;

namespace ActividadEnClase.Application.Companies;

public record CreateCompanyCommand(
    string Name,
    string Niu,
    string Address,
    int CityId,
    string Email
) : IRequest<int>;
