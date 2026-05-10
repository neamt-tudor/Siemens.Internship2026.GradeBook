using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;

public class GradeRepository : IGradeRepository
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GradeRepository> _logger;

    private const string DataUrl = "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw";

    public GradeRepository(HttpClient httpClient, ILogger<GradeRepository> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IEnumerable<Grade>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Fetching grades from external endpoint...");
            var response = await _httpClient.GetFromJsonAsync<GradeResponse>(DataUrl);

            return response?.Items ?? Enumerable.Empty<Grade>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch grades from the remote endpoint.");
            throw new HttpRequestException("Error retrieving data from the remote grade book service.", ex);
        }
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        var grades = await GetAllAsync();
        return grades.FirstOrDefault(g => g.Id == id);
    }
}