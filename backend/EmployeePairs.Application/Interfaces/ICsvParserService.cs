using EmployeePairs.Domain.Entities;

namespace EmployeePairs.Application.Interfaces;

public interface ICsvParserService
{
    List<EmployeeRecord> Parse(Stream csvStream);
}
