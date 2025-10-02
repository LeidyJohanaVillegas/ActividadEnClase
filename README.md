# ActividadEnClase

Proyecto de API REST para gestión de empresas y sucursales con arquitectura limpia.

## Estructura del Proyecto

- **ActividadEnClase.Domain**: Entidades del dominio (Country, Region, City, Company, Branch)
- **ActividadEnClase.Application**: Lógica de aplicación, interfaces y handlers
- **ActividadEnClase.Infrastructure**: Persistencia de datos, DbContext y configuraciones
- **ActividadEnClase.Api**: API REST con controllers y DTOs

## Entidades

### Country
- Id, Name

### Region  
- Id, Name, CountryId

### City
- Id, Name, RegionId

### Company
- Id, Name, Niu (UK), Address, CityId, Email

### Branch
- Id, NumberComercial, Address, Email, ContactName, Phone, CityId, CompanyId

## Tecnologías

- .NET 9.0
- Entity Framework Core
- MediatR
- AutoMapper
- SQL Server
- Docker

## Ejecución

### Con Docker
```bash
cd docker
docker-compose up
```

### Local
```bash
dotnet run --project ActividadEnClase.Api
```

## Endpoints

- GET /api/companies - Obtener todas las empresas
- GET /api/companies/{id} - Obtener empresa por ID
- POST /api/companies - Crear nueva empresa

## Base de Datos

La aplicación usa SQL Server LocalDB por defecto. La cadena de conexión se puede modificar en `appsettings.json`.
