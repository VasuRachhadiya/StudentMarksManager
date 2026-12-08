using System.ComponentModel.DataAnnotations;

namespace StudentMarksManager.Models.ViewModels;

/// <summary>
/// Form input ViewModel for creating a new student and their subject-wise marks.
/// </summary>
public class StudentMarkEntryViewModel
{
    public static IReadOnlyList<string> DefaultSubjectNames { get; } =
    [
        "Mathematics",
        "Science",
        "English",
        "History",
        "Computer Science"
    ];

    [Required(ErrorMessage = "Student name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Student name must be between 2 and 100 characters.")]
    [Display(Name = "Student Name")]
    public string StudentName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Roll number is required.")]
    [StringLength(20, ErrorMessage = "Roll number cannot exceed 20 characters.")]
    [Display(Name = "Roll Number")]
    public string RollNumber { get; set; } = string.Empty;

    public List<SubjectMarkViewModel> Subjects { get; set; } = CreateDefaultSubjects();

    /// <summary>
    /// Creates a fresh list of the default subjects initialized to 100 maximum marks each.
    /// </summary>
    public static List<SubjectMarkViewModel> CreateDefaultSubjects()
    {
        return DefaultSubjectNames
            .Select(name => new SubjectMarkViewModel
            {
                SubjectName = name,
                MarksObtained = 0,
                MaxMarks = 100
            })
            .ToList();
    }
}
