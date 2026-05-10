using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class GradeService : IGradeService
{
    private readonly IGradeReader _gradeReader;

    public GradeService(IGradeReader gradeReader)
    {
        _gradeReader = gradeReader;
    }

    public async Task<IEnumerable<Grade>> GetAllAsync()
    {
        return await _gradeReader.GetAllAsync();
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        return await _gradeReader.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Grade>> GetTopNPassingActiveGradesAsync(int n)
    {
        var grades = await _gradeReader.GetAllAsync();

        return grades
            .Where(g => g.IsActive && g.Value >= 5)
            .Take(n);
    }
}
