using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.DependencyInjection;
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

    [Fact]
    public void GetStudentResultById_ReturnsRecordOrNull()
    {
        var service = new AcademicResultService();
        var all = service.GetAllStudentResults();
        Assert.Equal(["1", "2", "3"], all.Select(s => s.RollNumber).ToArray());

        var first = all.First();

        var found = service.GetStudentResultById(first.Id);
        Assert.NotNull(found);
        Assert.Equal(first.RollNumber, found.RollNumber);

        Assert.Null(service.GetStudentResultById(9999));
        Assert.Null(service.GetStudentResultById(0));
    }

    [Fact]
    public void GetAllStudentResults_OrdersSequentiallyByNumericRollNumber()
    {
        var repo = new InMemoryStudentMarksRepository();
        var service = new AcademicResultService(repo);

        service.AddStudentResult(CreateEntry("Second Student", "2", 80, 80, 80, 80, 80));
        service.AddStudentResult(CreateEntry("First Student", "1", 75, 75, 75, 75, 75));
        service.AddStudentResult(CreateEntry("Tenth Student", "10", 90, 90, 90, 90, 90));
        service.AddStudentResult(CreateEntry("Third Student", "3", 65, 65, 65, 65, 65));

        var orderedRolls = service.GetAllStudentResults().Select(s => s.RollNumber).ToArray();
        Assert.Equal(["1", "2", "3", "10"], orderedRolls);
    }

    [Fact]
    public void UpdateStudentResult_RecalculatesTotalsStatusAndAllowsOwnRollNumber()
    {
        var service = new AcademicResultService();
        // Rohan Verma (R103) is seeded with Science=28 (Fail). Update Science to 78 -> should become Pass.
        var failingSeed = service.GetAllStudentResults().First(s => s.ResultStatus == "Fail");

        var updatedEntry = CreateEntry(
            $"{failingSeed.StudentName} Updated",
            failingSeed.RollNumber,
            75, 78, 62, 58, 70);

        var updated = service.UpdateStudentResult(failingSeed.Id, updatedEntry);

        Assert.NotNull(updated);
        Assert.Equal(failingSeed.Id, updated.Id);
        Assert.Equal(343, updated.TotalMarksObtained);
        Assert.Equal(68.60m, updated.Percentage);
        Assert.Equal("Pass", updated.ResultStatus);

        var persisted = service.GetStudentResultById(failingSeed.Id);
        Assert.NotNull(persisted);
        Assert.Equal("Pass", persisted.ResultStatus);
        Assert.Equal($"{failingSeed.StudentName} Updated", persisted.StudentName);
    }

    [Fact]
    public void UpdateStudentResult_RejectsDuplicateRollNumberOfAnotherStudentAndHandlesMissingId()
    {
        var service = new AcademicResultService();
        var all = service.GetAllStudentResults();
        var first = all[0];
        var second = all[1];

        var conflictingUpdate = CreateEntry(first.StudentName, second.RollNumber.ToLowerInvariant(), 80, 80, 80, 80, 80);
        Assert.Throws<InvalidOperationException>(() => service.UpdateStudentResult(first.Id, conflictingUpdate));

        var missingUpdate = CreateEntry("Ghost Student", "R999", 80, 80, 80, 80, 80);
        Assert.Null(service.UpdateStudentResult(9999, missingUpdate));
    }

    [Fact]
    public void DeleteStudentResult_RemovesRecordAndReturnsFalseWhenMissing()
    {
        var service = new AcademicResultService();
        var initialCount = service.GetAllStudentResults().Count;
        var target = service.GetAllStudentResults().First();

        Assert.True(service.DeleteStudentResult(target.Id));
        Assert.Equal(initialCount - 1, service.GetAllStudentResults().Count);
        Assert.Null(service.GetStudentResultById(target.Id));
        Assert.False(service.RollNumberExists(target.RollNumber));

        Assert.False(service.DeleteStudentResult(target.Id));
        Assert.False(service.DeleteStudentResult(9999));
    }

    [Fact]
    public void EnvironmentXmlRepository_SharesDataProtectionKeysAcrossSeparateInstances()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"dp-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        try
        {
            var generatorServices = new ServiceCollection();
            generatorServices.AddDataProtection()
                .SetApplicationName("StudentMarksManager")
                .PersistKeysToFileSystem(new DirectoryInfo(tempDir));
            using var generatorProvider = generatorServices.BuildServiceProvider();
            var generatorProtector = generatorProvider.GetDataProtector("TestPurpose");
            _ = generatorProtector.Protect("warmup");

            var keyFile = Directory.GetFiles(tempDir, "key-*.xml").Single();
            var keyXml = File.ReadAllText(keyFile);

            var instance1 = new ServiceCollection();
            instance1.AddDataProtection()
                .SetApplicationName("StudentMarksManager")
                .AddKeyManagementOptions(opts =>
                {
                    opts.XmlRepository = new EnvironmentXmlRepository(keyXml);
                    opts.AutoGenerateKeys = false;
                });

            var instance2 = new ServiceCollection();
            instance2.AddDataProtection()
                .SetApplicationName("StudentMarksManager")
                .AddKeyManagementOptions(opts =>
                {
                    opts.XmlRepository = new EnvironmentXmlRepository(keyXml);
                    opts.AutoGenerateKeys = false;
                });

            using var sp1 = instance1.BuildServiceProvider();
            using var sp2 = instance2.BuildServiceProvider();

            var cipherText = sp1.GetDataProtector("Antiforgery").Protect("secret-token-value");
            var plainText = sp2.GetDataProtector("Antiforgery").Unprotect(cipherText);

            Assert.Equal("secret-token-value", plainText);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }
}
