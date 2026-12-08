using System.ComponentModel.DataAnnotations;
using StudentMarksManager.Models.ViewModels;
using StudentMarksManager.Services;

namespace StudentMarksManager.Tests;

public class AcademicResultServiceTests
{
    private static StudentMarkEntryViewModel CreateEntry(
        string name,
        string rollNumber,
        params int[] marks)
    {
        var subjectNames = StudentMarkEntryViewModel.DefaultSubjectNames;
        var subjects = marks
            .Select((mark, idx) => new SubjectMarkViewModel
            {
                SubjectName = idx < subjectNames.Count ? subjectNames[idx] : $"Subject {idx + 1}",
                MarksObtained = mark,
                MaxMarks = 100
            })
            .ToList();

        return new StudentMarkEntryViewModel
        {
            StudentName = name,
            RollNumber = rollNumber,
            Subjects = subjects
        };
    }

    [Fact]
    public void CalculateResult_ComputesExactTotalAndTwoDecimalRounding()
    {
        var service = new AcademicResultService();
        var entry = new StudentMarkEntryViewModel
        {
            StudentName = "Meera Nair",
            RollNumber = "R201",
            Subjects =
            [
                new SubjectMarkViewModel { SubjectName = "Mathematics", MarksObtained = 67, MaxMarks = 100 },
                new SubjectMarkViewModel { SubjectName = "Science", MarksObtained = 67, MaxMarks = 100 },
                new SubjectMarkViewModel { SubjectName = "English", MarksObtained = 66, MaxMarks = 100 }
            ]
        };

        // 200 / 300 * 100 = 66.6666... -> 66.67
        var result = service.CalculateResult(entry);

        Assert.Equal(200, result.TotalMarksObtained);
        Assert.Equal(300, result.TotalMaxMarks);
        Assert.Equal(66.67m, result.Percentage);
        Assert.Equal("Pass", result.ResultStatus);
    }

    [Fact]
    public void CalculateResult_ReturnsPass_WhenAllSubjectsAtLeast35AndOverallAtLeast40Percent()
    {
        var service = new AcademicResultService();
        // 35 + 35 + 40 + 45 + 45 = 200 / 500 = 40.00%
        var entry = CreateEntry("Karan Mehta", "R202", 35, 35, 40, 45, 45);

        var result = service.CalculateResult(entry);

        Assert.Equal(200, result.TotalMarksObtained);
        Assert.Equal(500, result.TotalMaxMarks);
        Assert.Equal(40.00m, result.Percentage);
        Assert.Equal("Pass", result.ResultStatus);
    }

    [Fact]
    public void CalculateResult_ReturnsFail_WhenSingleSubjectBelow35EvenIfOverallAbove40Percent()
    {
        var service = new AcademicResultService();
        // 100 + 100 + 100 + 100 + 34 = 434 / 500 = 86.80%, but one subject is 34 (< 35)
        var entry = CreateEntry("Neha Kapoor", "R203", 100, 100, 100, 100, 34);

        var result = service.CalculateResult(entry);

        Assert.Equal(434, result.TotalMarksObtained);
        Assert.Equal(500, result.TotalMaxMarks);
        Assert.Equal(86.80m, result.Percentage);
        Assert.Equal("Fail", result.ResultStatus);
    }

    [Fact]
    public void CalculateResult_ReturnsFail_WhenAllSubjectsAtLeast35ButOverallBelow40Percent()
    {
        var service = new AcademicResultService();
        // 35 + 35 + 35 + 35 + 35 = 175 / 500 = 35.00% (< 40%)
        var entry = CreateEntry("Vikram Rao", "R204", 35, 35, 35, 35, 35);

        var result = service.CalculateResult(entry);

        Assert.Equal(175, result.TotalMarksObtained);
        Assert.Equal(35.00m, result.Percentage);
        Assert.Equal("Fail", result.ResultStatus);
    }

    [Theory]
    [InlineData(0, "Fail", 80.00)]
    [InlineData(100, "Pass", 100.00)]
    public void BoundaryValues_ZeroAndHundred_AreAcceptedByValidationAndService(
        int boundaryMark,
        string expectedStatus,
        double expectedPercentage)
    {
        var subjectModel = new SubjectMarkViewModel
        {
            SubjectName = "Mathematics",
            MarksObtained = boundaryMark,
            MaxMarks = 100
        };

        var validationResults = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(
            subjectModel,
            new ValidationContext(subjectModel),
            validationResults,
            validateAllProperties: true);

        Assert.True(isValid);
        Assert.Empty(validationResults);

        var service = new AcademicResultService();
        var entry = CreateEntry("Boundary Student", "R205", boundaryMark, 100, 100, 100, 100);
        var result = service.CalculateResult(entry);

        Assert.Equal((decimal)expectedPercentage, result.Percentage);
        Assert.Equal(expectedStatus, result.ResultStatus);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void BoundaryValues_MinusOneAndHundredOne_AreRejectedByValidationAndService(int invalidMark)
    {
        var subjectModel = new SubjectMarkViewModel
        {
            SubjectName = "Mathematics",
            MarksObtained = invalidMark,
            MaxMarks = 100
        };

        var validationResults = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(
            subjectModel,
            new ValidationContext(subjectModel),
            validationResults,
            validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(validationResults, r => r.ErrorMessage == "Marks must be between 0 and 100.");

        var service = new AcademicResultService();
        var entry = CreateEntry("Invalid Student", "R206", invalidMark, 80, 80, 80, 80);

        Assert.Throws<ArgumentOutOfRangeException>(() => service.CalculateResult(entry));
    }

    [Fact]
    public void AddStudentResult_PreSeedsStudentsAndRejectsDuplicateRollNumberCaseInsensitively()
    {
        var service = new AcademicResultService();
        var initial = service.GetAllStudentResults();
        Assert.True(initial.Count >= 2);

        var entry = CreateEntry("Ananya Desai", "R300", 80, 85, 90, 75, 88);
        var saved = service.AddStudentResult(entry);

        Assert.True(saved.Id > 0);
        Assert.True(service.RollNumberExists("r300"));

        var duplicate = CreateEntry("Another Name", " r300 ", 60, 60, 60, 60, 60);
        Assert.Throws<InvalidOperationException>(() => service.AddStudentResult(duplicate));
    }
}
