using EmployeePairs.Application.DTOs;

namespace EmployeePairs.Application.Interfaces;

public interface IEmployeeUploadService
{
    EmployeeUploadResultDto Process(Stream csvStream);
}
