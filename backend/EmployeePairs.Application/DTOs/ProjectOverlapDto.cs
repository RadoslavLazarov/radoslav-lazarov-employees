namespace EmployeePairs.Application.DTOs;

public record ProjectOverlapDto
{
    public int Employee1Id { get; init; }
    public int Employee2Id { get; init; }
    public int ProjectId { get; init; }
    public int DaysWorked { get; init; }
}
