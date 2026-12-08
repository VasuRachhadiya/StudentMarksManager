using StudentMarksManager.Models.ViewModels;

namespace StudentMarksManager.Services;

/// <summary>
/// Persistence abstraction for student academic records so storage backends (e.g., EF Core) can be swapped cleanly.
/// </summary>
public interface IStudentMarksRepository
{
    IReadOnlyList<StudentResultViewModel> GetAll();

    bool ExistsByRollNumber(string rollNumber);

    StudentResultViewModel Add(StudentResultViewModel calculatedResult);
}
