using StudentMarksManager.Models.ViewModels;

namespace StudentMarksManager.Services;

/// <summary>
/// Persistence abstraction for student academic records so storage backends (e.g., EF Core) can be swapped cleanly.
/// </summary>
public interface IStudentMarksRepository
{
    IReadOnlyList<StudentResultViewModel> GetAll();

    StudentResultViewModel? GetById(int id);

    bool ExistsByRollNumber(string rollNumber, int? excludeId = null);

    StudentResultViewModel Add(StudentResultViewModel calculatedResult);

    StudentResultViewModel? Update(StudentResultViewModel calculatedResult);

    bool Delete(int id);
}
