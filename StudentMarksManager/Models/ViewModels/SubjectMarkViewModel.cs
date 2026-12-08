using System.ComponentModel.DataAnnotations;

namespace StudentMarksManager.Models.ViewModels;

/// <summary>
/// Represents a single subject and the marks obtained by a student.
/// </summary>
public class SubjectMarkViewModel
{
    [Required(ErrorMessage = "Subject name is required.")]
    [StringLength(50, ErrorMessage = "Subject name cannot exceed 50 characters.")]
    [Display(Name = "Subject")]
    public string SubjectName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Marks obtained is required.")]
    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100.")]
    [Display(Name = "Marks Obtained")]
    public int MarksObtained { get; set; }

    [Range(1, 100, ErrorMessage = "Maximum marks must be between 1 and 100.")]
    [Display(Name = "Max Marks")]
    public int MaxMarks { get; set; } = 100;
}
