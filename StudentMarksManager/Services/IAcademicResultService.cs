using StudentMarksManager.Models.ViewModels;

namespace StudentMarksManager.Services;

/// <summary>
/// Service contract for calculating academic results and managing student marks records.
/// </summary>
public interface IAcademicResultService
{
    List<StudentResultViewModel> GetAllStudentResults();

    StudentResultViewModel? GetStudentResultById(int id);

    bool RollNumberExists(string rollNumber, int? excludeId = null);

    StudentResultViewModel CalculateResult(StudentMarkEntryViewModel entry, int id = 0);

    StudentResultViewModel AddStudentResult(StudentMarkEntryViewModel entry);

    StudentResultViewModel? UpdateStudentResult(int id, StudentMarkEntryViewModel entry);

    bool DeleteStudentResult(int id);
}
