using StudentMarksManager.Models.ViewModels;

namespace StudentMarksManager.Services;

/// <summary>
/// Thread-safe in-memory repository pre-seeded with sample student records.
/// </summary>
public sealed class InMemoryStudentMarksRepository : IStudentMarksRepository
{
    private readonly Lock _syncLock = new();
    private readonly List<StudentResultViewModel> _records = [];
    private int _nextId = 1;

    public InMemoryStudentMarksRepository(IEnumerable<StudentResultViewModel>? seedRecords = null)
    {
        if (seedRecords is null)
        {
            return;
        }

        foreach (var record in seedRecords)
        {
            var clone = CloneResult(record);
            clone.Id = _nextId++;
            _records.Add(clone);
        }
    }

    public IReadOnlyList<StudentResultViewModel> GetAll()
    {
        lock (_syncLock)
        {
            return _records.Select(CloneResult).ToList();
        }
    }

    public bool ExistsByRollNumber(string rollNumber)
    {
        if (string.IsNullOrWhiteSpace(rollNumber))
        {
            return false;
        }

        var normalized = rollNumber.Trim();
        lock (_syncLock)
        {
            return _records.Any(r =>
                string.Equals(r.RollNumber, normalized, StringComparison.OrdinalIgnoreCase));
        }
    }

    public StudentResultViewModel Add(StudentResultViewModel calculatedResult)
    {
        ArgumentNullException.ThrowIfNull(calculatedResult);

        var normalizedRoll = calculatedResult.RollNumber.Trim();

        lock (_syncLock)
        {
            // Re-check inside lock to prevent concurrent duplicate roll number insertion.
            if (_records.Any(r =>
                string.Equals(r.RollNumber, normalizedRoll, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    $"A student with roll number '{normalizedRoll}' already exists.");
            }

            var stored = CloneResult(calculatedResult);
            stored.Id = _nextId++;
            stored.RollNumber = normalizedRoll;
            stored.StudentName = stored.StudentName.Trim();
            _records.Add(stored);

            return CloneResult(stored);
        }
    }

    private static StudentResultViewModel CloneResult(StudentResultViewModel source)
    {
        return new StudentResultViewModel
        {
            Id = source.Id,
            StudentName = source.StudentName,
            RollNumber = source.RollNumber,
            TotalMarksObtained = source.TotalMarksObtained,
            TotalMaxMarks = source.TotalMaxMarks,
            Percentage = source.Percentage,
            ResultStatus = source.ResultStatus,
            Subjects = source.Subjects
                .Select(s => new SubjectMarkViewModel
                {
                    SubjectName = s.SubjectName,
                    MarksObtained = s.MarksObtained,
                    MaxMarks = s.MaxMarks
                })
                .ToList()
        };
    }
}
