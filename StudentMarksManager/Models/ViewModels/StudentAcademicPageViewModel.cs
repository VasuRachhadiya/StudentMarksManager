namespace StudentMarksManager.Models.ViewModels;

/// <summary>
/// Composite ViewModel bound to the Student Marks management page.
/// </summary>
public class StudentAcademicPageViewModel
{
    public StudentMarkEntryViewModel NewStudent { get; set; } = new();

    public List<StudentResultViewModel> Students { get; set; } = [];
}
