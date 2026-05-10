using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Interfaces;

namespace Siemens.Internship2026.GradeBook.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradeController : ControllerBase
{
    private readonly IGradeService _gradeService;
    private readonly ILogger<GradeController> _logger;

    public GradeController(IGradeService gradeService, ILogger<GradeController> logger)
    {
        _gradeService = gradeService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? limit)
    {
        _logger.LogInformation("GET api/grade called. Limit: {Limit}", limit);

        try
        {
            var (totalCount, averageValue) = await _gradeService.GetGradeStatisticsAsync();

            var dataResult = limit.HasValue
                ? await _gradeService.GetFilteredGradesAsync(limit.Value)
                : await _gradeService.GetFilteredGradesAsync(int.MaxValue);

            return Ok(new
            {
                Data = dataResult,
                Statistics = new
                {
                    TotalCount = totalCount,
                    AverageValue = Math.Round(averageValue, 2),
                    RetrievedAt = DateTime.UtcNow
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while fetching grades.");
            return StatusCode(500, "An internal server error occurred while retrieving data.");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET api/grade/{Id} called", id);

        if (id <= 0)
        {
            _logger.LogWarning("Invalid ID parameter provided: {Id}", id);
            return BadRequest("Id must be a positive integer.");
        }

        try
        {
            var grade = await _gradeService.GetGradeByIdAsync(id);
            if (grade == null)
            {
                _logger.LogWarning("Grade with ID {Id} not found", id);
                return NotFound($"Grade with Id {id} was not found.");
            }

            return Ok(grade);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while fetching grade {Id}", id);
            return StatusCode(500, "An error occurred while retrieving the grade.");
        }
    }
}