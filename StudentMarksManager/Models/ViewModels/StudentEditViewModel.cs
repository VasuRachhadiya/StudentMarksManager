using System.ComponentModel.DataAnnotations;

namespace StudentMarksManager.Models.ViewModels;

/// <summary>
/// Form input ViewModel for updating an existing student and their subject-wise marks.
/// </summary>
public class StudentEditViewModel : StudentMarkEntryViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Invalid student identifier.")]
    public int Id { get; set; }

    public static StudentEditViewModel FromResult(StudentResultViewModel result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return new StudentEditViewModel
        {
            Id = result.Id,
            StudentName = result.StudentName,
            RollNumber = result.RollNumber,
            Subjects = result.Subjects
                .Select(s => new SubjectMarkViewModel
                {
                    SubjectName = s.SubjectName,
                    MarksObtained = s.MarksObtained,
                    MaxMarks = s.MaxMarks
                })
                .ToList()
        };
    }
}
