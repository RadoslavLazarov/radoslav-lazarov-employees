namespace EmployeePairs.Application.DTOs;

public abstract record ApiResultDto
{
    public bool Success { get; init; }
    public string? Message { get; init; }
}
