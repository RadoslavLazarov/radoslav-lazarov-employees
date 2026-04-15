using EmployeePairs.Application.DTOs;
using EmployeePairs.Domain.Entities;

namespace EmployeePairs.Application.Interfaces;

public interface IEmployeePairService
{
    PairResultDto? FindLongestWorkingPair(List<EmployeeRecord> records);
}
