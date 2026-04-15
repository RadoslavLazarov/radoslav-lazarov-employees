using System.ComponentModel.DataAnnotations;
using EmployeePairs.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeePairs.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeUploadService _uploadService;

    public EmployeesController(IEmployeeUploadService uploadService)
    {
        _uploadService = uploadService;
    }

    [HttpPost("upload")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    public IActionResult Upload([Required] IFormFile file)
    {
        if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only CSV files are allowed.");

        using var stream = file.OpenReadStream();
        var uploadResult = _uploadService.Process(stream);

        if (!uploadResult.Success)
            return BadRequest(new { success = false, error = uploadResult.Message });

        return Ok(uploadResult);
    }
}
