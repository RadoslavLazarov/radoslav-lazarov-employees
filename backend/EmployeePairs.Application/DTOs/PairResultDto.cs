namespace EmployeePairs.Application.DTOs;

public record PairResultDto
{
    public int Employee1Id { get; init; }
    public int Employee2Id { get; init; }
    public int TotalDays { get; init; }
    public List<ProjectOverlapDto> CommonProjects { get; init; } = [];
}
