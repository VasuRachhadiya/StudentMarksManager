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

    public StudentResultViewModel? GetById(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        lock (_syncLock)
        {
            var match = _records.FirstOrDefault(r => r.Id == id);
            return match is null ? null : CloneResult(match);
        }
    }

    public bool ExistsByRollNumber(string rollNumber, int? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(rollNumber))
        {
            return false;
        }

        var normalized = rollNumber.Trim();
        lock (_syncLock)
        {
            return _records.Any(r =>
                (!excludeId.HasValue || r.Id != excludeId.Value) &&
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

    public StudentResultViewModel? Update(StudentResultViewModel calculatedResult)
    {
        ArgumentNullException.ThrowIfNull(calculatedResult);

        if (calculatedResult.Id <= 0)
        {
            return null;
        }

        var normalizedRoll = calculatedResult.RollNumber.Trim();

        lock (_syncLock)
        {
            var index = _records.FindIndex(r => r.Id == calculatedResult.Id);
            if (index < 0)
            {
                return null;
            }

            if (_records.Any(r =>
                r.Id != calculatedResult.Id &&
                string.Equals(r.RollNumber, normalizedRoll, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    $"A student with roll number '{normalizedRoll}' already exists.");
            }

            var updated = CloneResult(calculatedResult);
            updated.Id = calculatedResult.Id;
            updated.RollNumber = normalizedRoll;
            updated.StudentName = updated.StudentName.Trim();
            _records[index] = updated;

            return CloneResult(updated);
        }
    }

    public bool Delete(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        lock (_syncLock)
        {
            var index = _records.FindIndex(r => r.Id == id);
            if (index < 0)
            {
                return false;
            }

            _records.RemoveAt(index);
            return true;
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
