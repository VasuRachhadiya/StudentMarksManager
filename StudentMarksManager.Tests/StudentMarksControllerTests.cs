using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using StudentMarksManager.Controllers;
using StudentMarksManager.Models.ViewModels;
using StudentMarksManager.Services;

namespace StudentMarksManager.Tests;

public class StudentMarksControllerTests
{
    private static StudentMarksController CreateController(IAcademicResultService service)
    {
        var controller = new StudentMarksController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            },
            TempData = new TempDataDictionary(new DefaultHttpContext(), new InMemoryTempDataProvider())
        };
        return controller;
    }

    [Fact]
    public void Index_ReturnsViewWithSeededStudentsAndFiveDefaultSubjects()
    {
        var service = new AcademicResultService();
        var controller = CreateController(service);

        var actionResult = controller.Index();

        var viewResult = Assert.IsType<ViewResult>(actionResult);
        var model = Assert.IsType<StudentAcademicPageViewModel>(viewResult.Model);
        Assert.Equal(5, model.NewStudent.Subjects.Count);
        Assert.NotEmpty(model.Students);
    }

    [Fact]
    public void Details_ReturnsViewForExistingStudent_AndNotFoundForMissing()
    {
        var service = new AcademicResultService();
        var controller = CreateController(service);
        var existing = service.GetAllStudentResults().First();

        var foundResult = Assert.IsType<ViewResult>(controller.Details(existing.Id));
        var model = Assert.IsType<StudentResultViewModel>(foundResult.Model);
        Assert.Equal(existing.RollNumber, model.RollNumber);

        Assert.IsType<NotFoundResult>(controller.Details(9999));
    }

    [Fact]
    public void Create_WithValidEntry_SavesRecordSetsTempDataAndRedirectsToIndex()
    {
        var service = new AcademicResultService();
        var controller = CreateController(service);
        var initialCount = service.GetAllStudentResults().Count;

        var model = new StudentAcademicPageViewModel
        {
            NewStudent = new StudentMarkEntryViewModel
            {
                StudentName = "Divya Joshi",
                RollNumber = "R901",
                Subjects =
                [
                    new SubjectMarkViewModel { SubjectName = "Mathematics", MarksObtained = 82, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Science", MarksObtained = 79, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "English", MarksObtained = 88, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "History", MarksObtained = 74, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Computer Science", MarksObtained = 91, MaxMarks = 100 }
                ]
            }
        };

        var actionResult = controller.Create(model);

        var redirect = Assert.IsType<RedirectToActionResult>(actionResult);
        Assert.Equal(nameof(StudentMarksController.Index), redirect.ActionName);
        Assert.NotNull(controller.TempData["SuccessMessage"]);
        Assert.Equal(initialCount + 1, service.GetAllStudentResults().Count);
    }

    [Fact]
    public void Create_WithDuplicateRollNumber_ReturnsIndexViewWithModelErrorAndPreservedStudents()
    {
        var service = new AcademicResultService();
        var controller = CreateController(service);
        var existingRoll = service.GetAllStudentResults().First().RollNumber;

        var model = new StudentAcademicPageViewModel
        {
            NewStudent = new StudentMarkEntryViewModel
            {
                StudentName = "Duplicate Student",
                RollNumber = existingRoll.ToLowerInvariant(),
                Subjects =
                [
                    new SubjectMarkViewModel { SubjectName = "Mathematics", MarksObtained = 70, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Science", MarksObtained = 70, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "English", MarksObtained = 70, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "History", MarksObtained = 70, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Computer Science", MarksObtained = 70, MaxMarks = 100 }
                ]
            }
        };

        var actionResult = controller.Create(model);

        var viewResult = Assert.IsType<ViewResult>(actionResult);
        Assert.Equal("Index", viewResult.ViewName);
        Assert.False(controller.ModelState.IsValid);
        Assert.True(controller.ModelState.ContainsKey("NewStudent.RollNumber"));

        var returnedModel = Assert.IsType<StudentAcademicPageViewModel>(viewResult.Model);
        Assert.NotEmpty(returnedModel.Students);
        Assert.Equal("Duplicate Student", returnedModel.NewStudent.StudentName);
    }

    [Fact]
    public void Create_WithOutOfRangeMarks_ReturnsIndexViewWithValidationError()
    {
        var service = new AcademicResultService();
        var controller = CreateController(service);

        var model = new StudentAcademicPageViewModel
        {
            NewStudent = new StudentMarkEntryViewModel
            {
                StudentName = "Bad Marks",
                RollNumber = "R999",
                Subjects =
                [
                    new SubjectMarkViewModel { SubjectName = "Mathematics", MarksObtained = 105, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Science", MarksObtained = -5, MaxMarks = 100 }
                ]
            }
        };

        var actionResult = controller.Create(model);

        var viewResult = Assert.IsType<ViewResult>(actionResult);
        Assert.Equal("Index", viewResult.ViewName);
        Assert.False(controller.ModelState.IsValid);
        Assert.True(controller.ModelState.ContainsKey("NewStudent.Subjects[0].MarksObtained"));
        Assert.True(controller.ModelState.ContainsKey("NewStudent.Subjects[1].MarksObtained"));
    }

    [Fact]
    public void Edit_Get_ReturnsEditViewModelForExistingStudent_AndNotFoundForMissing()
    {
        var service = new AcademicResultService();
        var controller = CreateController(service);
        var existing = service.GetAllStudentResults().First();

        var viewResult = Assert.IsType<ViewResult>(controller.Edit(existing.Id));
        var editModel = Assert.IsType<StudentEditViewModel>(viewResult.Model);
        Assert.Equal(existing.Id, editModel.Id);
        Assert.Equal(existing.StudentName, editModel.StudentName);
        Assert.Equal(existing.Subjects.Count, editModel.Subjects.Count);

        Assert.IsType<NotFoundResult>(controller.Edit(9999));
    }

    [Fact]
    public void Edit_Post_WithValidChanges_UpdatesRecordSetsTempDataAndRedirectsToIndex()
    {
        var service = new AcademicResultService();
        var controller = CreateController(service);
        var failing = service.GetAllStudentResults().First(s => s.ResultStatus == "Fail");
        var editModel = StudentEditViewModel.FromResult(failing);
        editModel.StudentName = "Rohan Verma Jr.";
        foreach (var subject in editModel.Subjects)
        {
            subject.MarksObtained = 80;
        }

        var result = controller.Edit(failing.Id, editModel);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(StudentMarksController.Index), redirect.ActionName);
        Assert.NotNull(controller.TempData["SuccessMessage"]);

        var updated = service.GetStudentResultById(failing.Id);
        Assert.NotNull(updated);
        Assert.Equal("Rohan Verma Jr.", updated.StudentName);
        Assert.Equal(80.00m, updated.Percentage);
        Assert.Equal("Pass", updated.ResultStatus);
    }

    [Fact]
    public void Edit_Post_WithDuplicateRollNumberOrInvalidMarksOrMismatchId_ReturnsExpectedResponses()
    {
        var service = new AcademicResultService();
        var controller = CreateController(service);
        var all = service.GetAllStudentResults();
        var first = all[0];
        var second = all[1];

        var mismatch = StudentEditViewModel.FromResult(first);
        Assert.IsType<BadRequestResult>(controller.Edit(first.Id + 1, mismatch));

        var duplicateRoll = StudentEditViewModel.FromResult(first);
        duplicateRoll.RollNumber = second.RollNumber;
        var dupView = Assert.IsType<ViewResult>(controller.Edit(first.Id, duplicateRoll));
        Assert.Equal("Edit", dupView.ViewName);
        Assert.True(controller.ModelState.ContainsKey("RollNumber"));

        var controller2 = CreateController(service);
        var badMarks = StudentEditViewModel.FromResult(first);
        badMarks.Subjects[0].MarksObtained = 120;
        var badView = Assert.IsType<ViewResult>(controller2.Edit(first.Id, badMarks));
        Assert.Equal("Edit", badView.ViewName);
        Assert.True(controller2.ModelState.ContainsKey("Subjects[0].MarksObtained"));
    }

    [Fact]
    public void Delete_GetAndPost_RemovesRecordAndHandlesMissingId()
    {
        var service = new AcademicResultService();
        var controller = CreateController(service);
        var target = service.GetAllStudentResults().First();

        var confirmView = Assert.IsType<ViewResult>(controller.Delete(target.Id));
        var model = Assert.IsType<StudentResultViewModel>(confirmView.Model);
        Assert.Equal(target.Id, model.Id);

        Assert.IsType<NotFoundResult>(controller.Delete(9999));

        var deleteRedirect = Assert.IsType<RedirectToActionResult>(controller.DeleteConfirmed(target.Id));
        Assert.Equal(nameof(StudentMarksController.Index), deleteRedirect.ActionName);
        Assert.NotNull(controller.TempData["SuccessMessage"]);
        Assert.Null(service.GetStudentResultById(target.Id));

        var controller2 = CreateController(service);
        var missingRedirect = Assert.IsType<RedirectToActionResult>(controller2.DeleteConfirmed(target.Id));
        Assert.Equal(nameof(StudentMarksController.Index), missingRedirect.ActionName);
        Assert.NotNull(controller2.TempData["ErrorMessage"]);
    }

    private sealed class InMemoryTempDataProvider : ITempDataProvider
    {
        private readonly Dictionary<string, object?> _store = [];

        public IDictionary<string, object?> LoadTempData(HttpContext context) =>
            new Dictionary<string, object?>(_store);

        public void SaveTempData(HttpContext context, IDictionary<string, object?> values)
        {
            _store.Clear();
            foreach (var kvp in values)
            {
                _store[kvp.Key] = kvp.Value;
            }
        }
    }
}
