using EmployeePairs.Application.Interfaces;
using EmployeePairs.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeePairs.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICsvParserService, CsvParserService>();
        services.AddScoped<IEmployeePairService, EmployeePairService>();
        services.AddScoped<IEmployeeUploadService, EmployeeUploadService>();
        return services;
    }
}
