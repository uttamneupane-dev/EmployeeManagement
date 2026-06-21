namespace EmployeeManagement.Application.Features.Departments.DTOs;

public sealed record DepartmentDto(
    int DepartmentId,
    string DepartmentName,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
