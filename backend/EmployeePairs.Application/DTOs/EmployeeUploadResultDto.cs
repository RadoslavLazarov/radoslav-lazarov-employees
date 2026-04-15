namespace EmployeePairs.Application.DTOs;

public record EmployeeUploadResultDto : ApiResultDto
{
    public PairResultDto? Result { get; init; }
}
