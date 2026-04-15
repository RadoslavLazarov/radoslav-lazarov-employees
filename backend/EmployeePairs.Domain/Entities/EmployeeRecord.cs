namespace EmployeePairs.Domain.Entities;

public record EmployeeRecord
{
    public int EmpId { get; init; }
    public int ProjectId { get; init; }
    public DateTime DateFrom { get; init; }
    public DateTime DateTo { get; init; }
}
