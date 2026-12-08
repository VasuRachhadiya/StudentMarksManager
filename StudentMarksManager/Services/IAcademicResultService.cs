using StudentMarksManager.Models.ViewModels;

namespace StudentMarksManager.Services;

/// <summary>
/// Service contract for calculating academic results and managing student marks records.
/// </summary>
public interface IAcademicResultService
{
    List<StudentResultViewModel> GetAllStudentResults();

    bool RollNumberExists(string rollNumber);

    StudentResultViewModel CalculateResult(StudentMarkEntryViewModel entry, int id = 0);

    StudentResultViewModel AddStudentResult(StudentMarkEntryViewModel entry);
}
