using Microsoft.AspNetCore.Mvc;
using StudentMarksManager.Models.ViewModels;
using StudentMarksManager.Services;

namespace StudentMarksManager.Controllers;

/// <summary>
/// Handles listing, creating, viewing, editing, and deleting student subject-wise academic marks records.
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

    [HttpGet]
    public IActionResult Details(int id)
    {
        var student = _academicResultService.GetStudentResultById(id);
        if (student is null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var model = new StudentMarkEntryViewModel
        {
            Subjects = StudentMarkEntryViewModel.CreateDefaultSubjects()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StudentMarkEntryViewModel model)
    {
        model ??= new StudentMarkEntryViewModel();

        ValidateEntryRules(model, string.Empty);

        if (!ModelState.IsValid)
        {
            EnsureSubjectsForEntry(model);
            return View("Create", model);
        }

        try
        {
            var created = _academicResultService.AddStudentResult(model);
            TempData["SuccessMessage"] =
                $"Record saved for {created.StudentName} (Roll No: {created.RollNumber}) — " +
                $"{created.TotalMarksObtained}/{created.TotalMaxMarks} ({created.Percentage:F2}%), Status: {created.ResultStatus}.";

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(StudentMarkEntryViewModel.RollNumber), ex.Message);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        EnsureSubjectsForEntry(model);
        return View("Create", model);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var student = _academicResultService.GetStudentResultById(id);
        if (student is null)
        {
            return NotFound();
        }

        return View(StudentEditViewModel.FromResult(student));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, StudentEditViewModel model)
    {
        if (model is null || id != model.Id)
        {
            return BadRequest();
        }

        ValidateEntryRules(model, string.Empty, excludeId: id);

        if (!ModelState.IsValid)
        {
            EnsureSubjectsForEdit(model, id);
            return View("Edit", model);
        }

        try
        {
            var updated = _academicResultService.UpdateStudentResult(id, model);
            if (updated is null)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                $"Updated record for {updated.StudentName} (Roll No: {updated.RollNumber}) — " +
                $"{updated.TotalMarksObtained}/{updated.TotalMaxMarks} ({updated.Percentage:F2}%), Status: {updated.ResultStatus}.";

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(StudentEditViewModel.RollNumber), ex.Message);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        EnsureSubjectsForEdit(model, id);
        return View("Edit", model);
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var student = _academicResultService.GetStudentResultById(id);
        if (student is null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var existing = _academicResultService.GetStudentResultById(id);
        var deleted = _academicResultService.DeleteStudentResult(id);

        if (!deleted)
        {
            TempData["ErrorMessage"] = $"Student record #{id} was not found or has already been removed.";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] =
            $"Deleted record for {existing?.StudentName ?? "student"} (Roll No: {existing?.RollNumber ?? id.ToString()}).";

        return RedirectToAction(nameof(Index));
    }

    private static void EnsureSubjectsForEntry(StudentMarkEntryViewModel model)
    {
        if (model.Subjects is null || model.Subjects.Count == 0)
        {
            model.Subjects = StudentMarkEntryViewModel.CreateDefaultSubjects();
        }
    }

    private void EnsureSubjectsForEdit(StudentEditViewModel model, int id)
    {
        if (model.Subjects is { Count: > 0 })
        {
            return;
        }

        var existing = _academicResultService.GetStudentResultById(id);
        model.Subjects = existing is not null
            ? StudentEditViewModel.FromResult(existing).Subjects
            : StudentMarkEntryViewModel.CreateDefaultSubjects();
    }

    private void ValidateEntryRules(
        StudentMarkEntryViewModel entry,
        string prefix,
        int? excludeId = null)
    {
        static string FieldKey(string p, string name) => string.IsNullOrEmpty(p) ? name : $"{p}.{name}";

        if (!string.IsNullOrWhiteSpace(entry.StudentName) && entry.StudentName.Trim().Length < 2)
        {
            ModelState.AddModelError(
                FieldKey(prefix, nameof(StudentMarkEntryViewModel.StudentName)),
                "Student name must be at least 2 characters.");
        }

        if (!string.IsNullOrWhiteSpace(entry.RollNumber) &&
            _academicResultService.RollNumberExists(entry.RollNumber, excludeId))
        {
            ModelState.AddModelError(
                FieldKey(prefix, nameof(StudentMarkEntryViewModel.RollNumber)),
                $"Roll number '{entry.RollNumber.Trim()}' already exists.");
        }

        if (entry.Subjects is null || entry.Subjects.Count == 0)
        {
            ModelState.AddModelError(
                FieldKey(prefix, nameof(StudentMarkEntryViewModel.Subjects)),
                "At least one subject mark entry is required.");
            return;
        }

        for (var i = 0; i < entry.Subjects.Count; i++)
        {
            var subject = entry.Subjects[i];
            if (subject is null)
            {
                ModelState.AddModelError(FieldKey(prefix, $"Subjects[{i}]"), "Subject entry cannot be empty.");
                continue;
            }

            if (subject.MarksObtained is < AcademicResultService.MinAllowedMark or > AcademicResultService.MaxAllowedMark)
            {
                ModelState.AddModelError(
                    FieldKey(prefix, $"Subjects[{i}].MarksObtained"),
                    "Marks must be between 0 and 100.");
            }
            else if (subject.MarksObtained > subject.MaxMarks)
            {
                ModelState.AddModelError(
                    FieldKey(prefix, $"Subjects[{i}].MarksObtained"),
                    $"Marks obtained cannot exceed maximum marks ({subject.MaxMarks}).");
            }
        }
    }
}
