using Microsoft.AspNetCore.Mvc;
using StudentMarksManager.Models.ViewModels;
using StudentMarksManager.Services;

namespace StudentMarksManager.Controllers;

/// <summary>
/// Handles displaying and adding student subject-wise academic marks records.
/// </summary>
public class StudentMarksController : Controller
{
    private readonly IAcademicResultService _academicResultService;

    public StudentMarksController(IAcademicResultService academicResultService)
    {
        _academicResultService = academicResultService ?? throw new ArgumentNullException(nameof(academicResultService));
    }

    [HttpGet]
    public IActionResult Index()
    {
        var model = new StudentAcademicPageViewModel
        {
            NewStudent = new StudentMarkEntryViewModel
            {
                Subjects = StudentMarkEntryViewModel.CreateDefaultSubjects()
            },
            Students = _academicResultService.GetAllStudentResults()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StudentAcademicPageViewModel model)
    {
        model ??= new StudentAcademicPageViewModel();
        model.NewStudent ??= new StudentMarkEntryViewModel();

        ValidateEntryRules(model.NewStudent);

        if (!ModelState.IsValid)
        {
            if (model.NewStudent.Subjects is null || model.NewStudent.Subjects.Count == 0)
            {
                model.NewStudent.Subjects = StudentMarkEntryViewModel.CreateDefaultSubjects();
            }

            model.Students = _academicResultService.GetAllStudentResults();
            return View("Index", model);
        }

        try
        {
            var created = _academicResultService.AddStudentResult(model.NewStudent);
            TempData["SuccessMessage"] =
                $"Record saved for {created.StudentName} (Roll No: {created.RollNumber}) — " +
                $"{created.TotalMarksObtained}/{created.TotalMaxMarks} ({created.Percentage:F2}%), Status: {created.ResultStatus}.";

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("NewStudent.RollNumber", ex.Message);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        model.Students = _academicResultService.GetAllStudentResults();
        return View("Index", model);
    }

    private void ValidateEntryRules(StudentMarkEntryViewModel entry)
    {
        if (!string.IsNullOrWhiteSpace(entry.StudentName) && entry.StudentName.Trim().Length < 2)
        {
            ModelState.AddModelError(
                "NewStudent.StudentName",
                "Student name must be at least 2 characters.");
        }

        if (!string.IsNullOrWhiteSpace(entry.RollNumber) &&
            _academicResultService.RollNumberExists(entry.RollNumber))
        {
            ModelState.AddModelError(
                "NewStudent.RollNumber",
                $"Roll number '{entry.RollNumber.Trim()}' already exists.");
        }

        if (entry.Subjects is null || entry.Subjects.Count == 0)
        {
            ModelState.AddModelError(
                "NewStudent.Subjects",
                "At least one subject mark entry is required.");
            return;
        }

        for (var i = 0; i < entry.Subjects.Count; i++)
        {
            var subject = entry.Subjects[i];
            if (subject is null)
            {
                ModelState.AddModelError($"NewStudent.Subjects[{i}]", "Subject entry cannot be empty.");
                continue;
            }

            if (subject.MarksObtained is < AcademicResultService.MinAllowedMark or > AcademicResultService.MaxAllowedMark)
            {
                ModelState.AddModelError(
                    $"NewStudent.Subjects[{i}].MarksObtained",
                    "Marks must be between 0 and 100.");
            }
            else if (subject.MarksObtained > subject.MaxMarks)
            {
                ModelState.AddModelError(
                    $"NewStudent.Subjects[{i}].MarksObtained",
                    $"Marks obtained cannot exceed maximum marks ({subject.MaxMarks}).");
            }
        }
    }
}
