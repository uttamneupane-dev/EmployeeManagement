using EmployeeManagement.Application.Features.Departments.DTOs;
using EmployeeManagement.Application.Shared;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments;

// ── Queries ───────────────────────────────────────────────────────────────────

public sealed record GetAllDepartmentsQuery : IRequest<ApiResult<IReadOnlyList<DepartmentDto>>>;
public sealed record GetDepartmentByIdQuery(int DepartmentId) : IRequest<ApiResult<DepartmentDto>>;

// ── Handlers ──────────────────────────────────────────────────────────────────

public sealed class GetAllDepartmentsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetAllDepartmentsQuery, ApiResult<IReadOnlyList<DepartmentDto>>>
{
    public async Task<ApiResult<IReadOnlyList<DepartmentDto>>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var departments = await unitOfWork.Repository<Department>()
            .FindAsync(d => d.IsActive, cancellationToken);

        var dtos = departments
            .Select(d => new DepartmentDto(d.DepartmentId, d.DepartmentName, d.IsActive, d.CreatedAt, d.UpdatedAt))
            .ToList()
            .AsReadOnly();

        return ApiResult<IReadOnlyList<DepartmentDto>>.Success(dtos);
    }
}

public sealed class GetDepartmentByIdQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetDepartmentByIdQuery, ApiResult<DepartmentDto>>
{
    public async Task<ApiResult<DepartmentDto>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var department = await unitOfWork.Repository<Department>()
            .GetByIdAsync(request.DepartmentId, cancellationToken);

        if (department is null)
            return ApiResult<DepartmentDto>.NotFound($"Department with Id {request.DepartmentId} was not found.");

        return ApiResult<DepartmentDto>.Success(
            new DepartmentDto(department.DepartmentId, department.DepartmentName, department.IsActive, department.CreatedAt, department.UpdatedAt));
    }
}
