using System.Globalization;
using EmployeePairs.Application.Constants;
using EmployeePairs.Application.Interfaces;
using EmployeePairs.Domain.Entities;

namespace EmployeePairs.Application.Services;

public class CsvParserService : ICsvParserService
{
    public List<EmployeeRecord> Parse(Stream csvStream)
    {
        var records = new List<EmployeeRecord>();

        using var reader = new StreamReader(csvStream);

        while (reader.ReadLine() is { } line)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var parts = line.Split(',');

            if (parts.Length < 4)
                continue;

            var empIdRaw = parts[0].Trim();
            var projectIdRaw = parts[1].Trim();
            var dateFromRaw = parts[2].Trim();
            var dateToRaw = parts[3].Trim();

            if (!int.TryParse(empIdRaw, out var empId))
                continue;

            if (!int.TryParse(projectIdRaw, out var projectId))
                continue;

            if (!TryParseDate(dateFromRaw, out var dateFrom))
                continue;

            var dateTo = DateTime.Today;
            if (!string.Equals(dateToRaw, "NULL", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrEmpty(dateToRaw))
            {
                if (!TryParseDate(dateToRaw, out dateTo))
                    continue;
            }

            records.Add(new EmployeeRecord
            {
                EmpId = empId,
                ProjectId = projectId,
                DateFrom = dateFrom,
                DateTo = dateTo
            });
        }

        return records;
    }

    private static bool TryParseDate(string input, out DateTime result)
    {
        if (DateTime.TryParseExact(
                input,
                DateFormats.Supported,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out result))
        {
            return true;
        }

        if (DateTime.TryParse(
                input,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out result))
        {
            return true;
        }

        result = default;
        return false;
    }
}
