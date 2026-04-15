using EmployeePairs.Application.DTOs;
using EmployeePairs.Application.Interfaces;
using EmployeePairs.Domain.Entities;

namespace EmployeePairs.Application.Services;

public class EmployeePairService : IEmployeePairService
{
    public PairResultDto? FindLongestWorkingPair(List<EmployeeRecord> records)
    {
        var bestPair = records
            .GroupBy(record => record.ProjectId)
            .SelectMany(project => project.ToList(), (project, empA) => new { project, empA })
            .SelectMany(pair => pair.project.Where(empB => empB.EmpId != pair.empA.EmpId && empB.EmpId > pair.empA.EmpId), (pair, empB) => new
            {
                Emp1 = pair.empA.EmpId,
                Emp2 = empB.EmpId,
                ProjectId = pair.project.Key,
                Days = GetOverlapDays(pair.empA, empB)
            })
            .Where(overlap => overlap.Days > 0)
            .GroupBy(overlap => (overlap.Emp1, overlap.Emp2))
            .MaxBy(pairGroup => pairGroup.Sum(overlap => overlap.Days));

        if (bestPair is null)
            return null;

        var (empA, empB) = bestPair.Key;

        return new PairResultDto
        {
            Employee1Id = empA,
            Employee2Id = empB,
            TotalDays = bestPair.Sum(overlap => overlap.Days),
            CommonProjects = bestPair.Select(overlap => new ProjectOverlapDto
            {
                Employee1Id = empA,
                Employee2Id = empB,
                ProjectId = overlap.ProjectId,
                DaysWorked = overlap.Days
            }).ToList()
        };
    }

    private static int GetOverlapDays(EmployeeRecord empA, EmployeeRecord empB)
    {
        var start = empA.DateFrom > empB.DateFrom ? empA.DateFrom : empB.DateFrom;
        var end = empA.DateTo < empB.DateTo ? empA.DateTo : empB.DateTo;
        return Math.Max(0, (end - start).Days);
    }
}
