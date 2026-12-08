using System.ComponentModel.DataAnnotations;

namespace StudentMarksManager.Models.ViewModels;

/// <summary>
/// Read-only ViewModel representing a calculated student academic record.
/// </summary>
public class StudentResultViewModel
{
    public int Id { get; set; }

    [Display(Name = "Student Name")]
    public string StudentName { get; set; } = string.Empty;

    [Display(Name = "Roll Number")]
    public string RollNumber { get; set; } = string.Empty;

    public List<SubjectMarkViewModel> Subjects { get; set; } = [];

    [Display(Name = "Total Marks")]
    public int TotalMarksObtained { get; set; }

    [Display(Name = "Maximum Marks")]
    public int TotalMaxMarks { get; set; }

    [DisplayFormat(DataFormatString = "{0:F2}")]
    [Display(Name = "Percentage")]
    public decimal Percentage { get; set; }

    [Display(Name = "Result")]
    public string ResultStatus { get; set; } = string.Empty;
}
