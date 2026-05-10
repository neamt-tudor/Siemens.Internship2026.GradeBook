using Microsoft.Extensions.Logging;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _repository;
    private readonly ILogger<GradeService> _logger;

    public GradeService(IGradeRepository repository, ILogger<GradeService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<Grade>> GetFilteredGradesAsync(int limitN)
    {
        if (limitN <= 0)
        {
            _logger.LogWarning("GetFilteredGradesAsync called with an invalid limit size: {Limit}", limitN);
            return Enumerable.Empty<Grade>();
        }

        var allGrades = await _repository.GetAllAsync();

        return allGrades
            .Where(g => g.IsActive && g.Value >= 5.0m) 
            .Take(limitN)
            .ToList();
    }

    public async Task<Grade?> GetGradeByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<(int TotalCount, decimal AverageValue)> GetGradeStatisticsAsync()
    {
        var allGrades = await _repository.GetAllAsync();
        var activeGrades = allGrades.Where(g => g.IsActive).ToList();

        int totalCount = activeGrades.Count;
        decimal averageValue = totalCount > 0 ? activeGrades.Average(g => g.Value) : 0;

        return (totalCount, averageValue);
    }
}