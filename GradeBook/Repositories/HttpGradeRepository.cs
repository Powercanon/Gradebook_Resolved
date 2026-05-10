using System.Net.Http.Json;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;

public class HttpGradeRepository : IGradeReader
{
    private readonly HttpClient _httpClient;
    private const string DataUrl =
        "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw/145b121103dd1f04e9d6fc535e9f46bd3f028e7e/grades.json";

    public HttpGradeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Grade>> GetAllAsync()
    {
        var grades = await _httpClient.GetFromJsonAsync<IEnumerable<Grade>>(DataUrl);
        return grades ?? Enumerable.Empty<Grade>();
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        var grades = await GetAllAsync();
        return grades.FirstOrDefault(g => g.Id == id);
    }
}
