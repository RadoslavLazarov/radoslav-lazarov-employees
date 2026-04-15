namespace EmployeePairs.Application.Constants;

public static class DateFormats
{
    public static readonly string[] Supported =
    [
        // ISO
        "yyyy-MM-dd",
        "yyyy/MM/dd",
        "yyyy.MM.dd",
        // US
        "MM/dd/yyyy",
        "M/d/yyyy",
        "MM-dd-yyyy",
        "MM.dd.yyyy",
        // EU
        "dd/MM/yyyy",
        "d/M/yyyy",
        "dd-MM-yyyy",
        "dd.MM.yyyy",
        // Other common
        "yyyy-M-d",
        "d-M-yyyy",
        "M-d-yyyy",
        "MMM dd, yyyy",
        "MMMM dd, yyyy",
        "dd MMM yyyy",
        "dd MMMM yyyy",
        "yyyyMMdd",
    ];
}
