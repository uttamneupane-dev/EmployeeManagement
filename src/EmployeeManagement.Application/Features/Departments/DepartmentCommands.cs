using EmployeeManagement.Application.Features.Departments.DTOs;
using EmployeeManagement.Application.Shared;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments;

// ── Commands ──────────────────────────────────────────────────────────────────

public sealed record CreateDepartmentCommand(string DepartmentName) : IRequest<ApiResult<DepartmentDto>>;
public sealed record UpdateDepartmentCommand(int DepartmentId, string DepartmentName) : IRequest<ApiResult<DepartmentDto>>;
public sealed record DeleteDepartmentCommand(int DepartmentId) : IRequest<ApiResult>;

// ── Validators ────────────────────────────────────────────────────────────────

public sealed class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentCommandValidator()
    {
        RuleFor(x => x.DepartmentName)
            .NotEmpty().WithMessage("Department name is required.")
            .MaximumLength(100).WithMessage("Department name must not exceed 100 characters.");
    }
}

public sealed class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("A valid Department Id is required.");

        RuleFor(x => x.DepartmentName)
            .NotEmpty().WithMessage("Department name is required.")
            .MaximumLength(100).WithMessage("Department name must not exceed 100 characters.");
    }
}

// ── Handlers ──────────────────────────────────────────────────────────────────

public sealed class CreateDepartmentCommandHandler(IUnitOfWork unitOfWork, IAppLogger<CreateDepartmentCommandHandler> logger)
    : IRequestHandler<CreateDepartmentCommand, ApiResult<DepartmentDto>>
{
    public async Task<ApiResult<DepartmentDto>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var existing = await unitOfWork.Repository<Department>()
            .FindAsync(d => d.DepartmentName == request.DepartmentName, cancellationToken);

        if (existing.Count > 0)
            return ApiResult<DepartmentDto>.Conflict($"Department '{request.DepartmentName}' already exists.");

        var department = Department.Create(request.DepartmentName);

        await unitOfWork.Repository<Department>().AddAsync(department, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Department '{Name}' created with Id {Id}.", request.DepartmentName, department.DepartmentId);

        return ApiResult<DepartmentDto>.Created(DepartmentMapper.ToDto(department));
    }
}

public sealed class UpdateDepartmentCommandHandler(IUnitOfWork unitOfWork, IAppLogger<UpdateDepartmentCommandHandler> logger)
    : IRequestHandler<UpdateDepartmentCommand, ApiResult<DepartmentDto>>
{
    public async Task<ApiResult<DepartmentDto>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await unitOfWork.Repository<Department>()
            .GetByIdAsync(request.DepartmentId, cancellationToken);

        if (department is null)
            return ApiResult<DepartmentDto>.NotFound($"Department with Id {request.DepartmentId} was not found.");

        var duplicate = await unitOfWork.Repository<Department>()
            .FindAsync(d => d.DepartmentName == request.DepartmentName && d.DepartmentId != request.DepartmentId, cancellationToken);

        if (duplicate.Count > 0)
            return ApiResult<DepartmentDto>.Conflict($"Department '{request.DepartmentName}' already exists.");

        department.Update(request.DepartmentName);

        unitOfWork.Repository<Department>().Update(department);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Department Id {Id} updated to '{Name}'.", request.DepartmentId, request.DepartmentName);

        return ApiResult<DepartmentDto>.Success(DepartmentMapper.ToDto(department));
    }
}

public sealed class DeleteDepartmentCommandHandler(IUnitOfWork unitOfWork, IAppLogger<DeleteDepartmentCommandHandler> logger)
    : IRequestHandler<DeleteDepartmentCommand, ApiResult>
{
    public async Task<ApiResult> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await unitOfWork.Repository<Department>()
            .GetByIdAsync(request.DepartmentId, cancellationToken);

        if (department is null)
            return ApiResult.NotFound($"Department with Id {request.DepartmentId} was not found.");

        department.Deactivate();

        unitOfWork.Repository<Department>().Update(department);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Department Id {Id} deactivated.", request.DepartmentId);

        return ApiResult.NoContent();
    }
}

// ── Shared mapper (file-scoped) ───────────────────────────────────────────────

file static class DepartmentMapper
{
    internal static DepartmentDto ToDto(Department d) =>
         new(d.DepartmentId, d.DepartmentName, d.IsActive, d.CreatedAt, d.UpdatedAt);
}
