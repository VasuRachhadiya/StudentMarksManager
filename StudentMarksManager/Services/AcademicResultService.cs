using Microsoft.Extensions.DependencyInjection;
using StudentMarksManager.Models.ViewModels;

namespace StudentMarksManager.Services;

/// <summary>
/// Computes subject totals, percentages, and pass/fail status, and delegates persistence to <see cref="IStudentMarksRepository"/>.
/// </summary>
public sealed class AcademicResultService : IAcademicResultService
{
    public const int MinimumSubjectPassMarks = 35;
    public const decimal MinimumOverallPassPercentage = 40.00m;
    public const int MinAllowedMark = 0;
    public const int MaxAllowedMark = 100;
    public const string PassStatus = "Pass";
    public const string FailStatus = "Fail";

    private readonly IStudentMarksRepository _repository;

    /// <summary>
    /// Parameterless constructor initializing a pre-seeded in-memory repository (useful for unit tests).
    /// </summary>
    public AcademicResultService()
    {
        _repository = CreateSeededInMemoryRepository();
    }

    [ActivatorUtilitiesConstructor]
    public AcademicResultService(IStudentMarksRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<StudentResultViewModel> GetAllStudentResults()
    {
        return _repository.GetAll().ToList();
    }

    public StudentResultViewModel? GetStudentResultById(int id)
    {
        return _repository.GetById(id);
    }

    public bool RollNumberExists(string rollNumber, int? excludeId = null)
    {
        return _repository.ExistsByRollNumber(rollNumber, excludeId);
    }

    public StudentResultViewModel CalculateResult(StudentMarkEntryViewModel entry, int id = 0)
    {
        return CalculateCore(entry, id);
    }

    public StudentResultViewModel AddStudentResult(StudentMarkEntryViewModel entry)
    {
        var calculated = CalculateResult(entry);
        return _repository.Add(calculated);
    }

    public StudentResultViewModel? UpdateStudentResult(int id, StudentMarkEntryViewModel entry)
    {
        if (id <= 0)
        {
            return null;
        }

        var calculated = CalculateResult(entry, id);
        return _repository.Update(calculated);
    }

    public bool DeleteStudentResult(int id)
    {
        return _repository.Delete(id);
    }

    public static InMemoryStudentMarksRepository CreateSeededInMemoryRepository()
    {
        var seedEntries = new[]
        {
            new StudentMarkEntryViewModel
            {
                StudentName = "Aarav Sharma",
                RollNumber = "R101",
                Subjects =
                [
                    new SubjectMarkViewModel { SubjectName = "Mathematics", MarksObtained = 88, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Science", MarksObtained = 92, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "English", MarksObtained = 85, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "History", MarksObtained = 78, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Computer Science", MarksObtained = 95, MaxMarks = 100 }
                ]
            },
            new StudentMarkEntryViewModel
            {
                StudentName = "Priya Patel",
                RollNumber = "R102",
                Subjects =
                [
                    new SubjectMarkViewModel { SubjectName = "Mathematics", MarksObtained = 76, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Science", MarksObtained = 68, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "English", MarksObtained = 72, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "History", MarksObtained = 64, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Computer Science", MarksObtained = 80, MaxMarks = 100 }
                ]
            },
            new StudentMarkEntryViewModel
            {
                StudentName = "Rohan Verma",
                RollNumber = "R103",
                Subjects =
                [
                    new SubjectMarkViewModel { SubjectName = "Mathematics", MarksObtained = 75, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Science", MarksObtained = 28, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "English", MarksObtained = 62, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "History", MarksObtained = 58, MaxMarks = 100 },
                    new SubjectMarkViewModel { SubjectName = "Computer Science", MarksObtained = 70, MaxMarks = 100 }
                ]
            }
        };

        var calculatedSeeds = seedEntries.Select(entry => CalculateCore(entry)).ToList();
        return new InMemoryStudentMarksRepository(calculatedSeeds);
    }

    private static StudentResultViewModel CalculateCore(StudentMarkEntryViewModel entry, int id = 0)
    {
        ArgumentNullException.ThrowIfNull(entry);

        var studentName = (entry.StudentName ?? string.Empty).Trim();
        var rollNumber = (entry.RollNumber ?? string.Empty).Trim();

        if (studentName.Length < 2)
        {
            throw new ArgumentException("Student name must be at least 2 characters.", nameof(entry));
        }

        if (string.IsNullOrWhiteSpace(rollNumber))
        {
            throw new ArgumentException("Roll number is required.", nameof(entry));
        }

        if (entry.Subjects is null || entry.Subjects.Count == 0)
        {
            throw new ArgumentException("At least one subject is required.", nameof(entry));
        }

        var normalizedSubjects = new List<SubjectMarkViewModel>(entry.Subjects.Count);
        foreach (var subject in entry.Subjects)
        {
            if (subject is null)
            {
                throw new ArgumentException("Subject entry cannot be null.", nameof(entry));
            }

            if (string.IsNullOrWhiteSpace(subject.SubjectName))
            {
                throw new ArgumentException("Subject name cannot be empty.", nameof(entry));
            }

            if (subject.MaxMarks is < 1 or > MaxAllowedMark)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(entry),
                    $"Maximum marks for '{subject.SubjectName}' must be between 1 and {MaxAllowedMark}.");
            }

            if (subject.MarksObtained is < MinAllowedMark or > MaxAllowedMark)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(entry),
                    $"Marks for '{subject.SubjectName}' must be between {MinAllowedMark} and {MaxAllowedMark}.");
            }

            if (subject.MarksObtained > subject.MaxMarks)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(entry),
                    $"Marks obtained ({subject.MarksObtained}) for '{subject.SubjectName}' cannot exceed maximum marks ({subject.MaxMarks}).");
            }

            normalizedSubjects.Add(new SubjectMarkViewModel
            {
                SubjectName = subject.SubjectName.Trim(),
                MarksObtained = subject.MarksObtained,
                MaxMarks = subject.MaxMarks
            });
        }

        var totalObtained = normalizedSubjects.Sum(s => s.MarksObtained);
        var totalMax = normalizedSubjects.Sum(s => s.MaxMarks);

        // Guard against division by zero even though MaxMarks >= 1 is enforced above.
        var percentage = totalMax > 0
            ? Math.Round(((decimal)totalObtained / totalMax) * 100m, 2)
            : 0.00m;

        var passedAllSubjects = normalizedSubjects.All(s => s.MarksObtained >= MinimumSubjectPassMarks);
        var passedOverall = percentage >= MinimumOverallPassPercentage;
        var resultStatus = (totalMax > 0 && passedAllSubjects && passedOverall)
            ? PassStatus
            : FailStatus;

        return new StudentResultViewModel
        {
            Id = id,
            StudentName = studentName,
            RollNumber = rollNumber,
            Subjects = normalizedSubjects,
            TotalMarksObtained = totalObtained,
            TotalMaxMarks = totalMax,
            Percentage = percentage,
            ResultStatus = resultStatus
        };
    }
}
