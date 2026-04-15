using EmployeePairs.Application.DTOs;
using EmployeePairs.Application.Interfaces;

namespace EmployeePairs.Application.Services;

public class EmployeeUploadService : IEmployeeUploadService
{
    private readonly ICsvParserService _csvParser;
    private readonly IEmployeePairService _pairService;

    public EmployeeUploadService(ICsvParserService csvParser, IEmployeePairService pairService)
    {
        _csvParser = csvParser;
        _pairService = pairService;
    }

    public EmployeeUploadResultDto Process(Stream csvStream)
    {
        var records = _csvParser.Parse(csvStream);

        if (records.Count == 0)
            return new EmployeeUploadResultDto { Success = false, Message = "No valid records found in the CSV file." };

        var result = _pairService.FindLongestWorkingPair(records);

        if (result is null)
            return new EmployeeUploadResultDto { Success = true, Message = "No overlapping employee pairs found." };

        return new EmployeeUploadResultDto { Success = true, Result = result };
    }
}
