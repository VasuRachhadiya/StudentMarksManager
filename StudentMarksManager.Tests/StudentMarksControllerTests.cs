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
