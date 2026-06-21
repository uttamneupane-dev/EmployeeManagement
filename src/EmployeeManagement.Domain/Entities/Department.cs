namespace EmployeeManagement.Domain.Entities;

public class Department
{
    public int DepartmentId { get; private set; }
    public string DepartmentName { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Department() { }

    private Department(string departmentName)
    {
        DepartmentName = departmentName;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public static Department Create(string departmentName)
    {
        if (string.IsNullOrWhiteSpace(departmentName))
            throw new ArgumentException("Department name cannot be empty.", nameof(departmentName));

        return new Department(departmentName);
    }

    public void Update(string departmentName)
    {
        if (string.IsNullOrWhiteSpace(departmentName))
            throw new ArgumentException("Department name cannot be empty.", nameof(departmentName));

        DepartmentName = departmentName;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
