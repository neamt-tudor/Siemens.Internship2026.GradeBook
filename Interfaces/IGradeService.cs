using Siemens.Internship2026.GradeBook.Models;
namespace Siemens.Internship2026.GradeBook.Interfaces;

public interface IGradeService
{
    Task<IEnumerable<Grade>> GetFilteredGradesAsync(int limitN);
    Task<Grade?> GetGradeByIdAsync(int id);
    Task<(int TotalCount, decimal AverageValue)> GetGradeStatisticsAsync();
}