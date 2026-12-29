using System.Text.Json;
using Microsoft.Maui.Storage;

namespace Coursework.Services;

public class StudentRecord
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public string FullName => $"{FirstName} {LastName}".Trim();

    public StudentRecord Clone() => new()
    {
        Id = Id,
        FirstName = FirstName,
        LastName = LastName,
        PhoneNumber = PhoneNumber,
        Email = Email,
        IsActive = IsActive
    };
}

public class StudentService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _storagePath = Path.Combine(FileSystem.AppDataDirectory, "students.json");
    private readonly List<StudentRecord> _students = new();

    public IReadOnlyList<StudentRecord> Students => _students;

    public StudentService()
    {
        Load();
    }

    public (bool Success, string? Error) AddStudent(StudentRecord student)
    {
        var validationError = ValidateStudent(student);
        if (validationError is not null)
            return (false, validationError);

        var id = student.Id.Trim();

        if (_students.Any(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase)))
            return (false, $"A student with ID \"{id}\" already exists.");

        _students.Add(new StudentRecord
        {
            Id = id,
            FirstName = student.FirstName.Trim(),
            LastName = student.LastName.Trim(),
            PhoneNumber = student.PhoneNumber.Trim(),
            Email = student.Email.Trim(),
            IsActive = true
        });

        Save();
        return (true, null);
    }

    public (bool Success, string? Error) UpdateStudent(string originalId, StudentRecord updated)
    {
        var existing = _students.FirstOrDefault(s =>
            string.Equals(s.Id, originalId, StringComparison.OrdinalIgnoreCase));

        if (existing is null)
            return (false, "Student not found.");

        var validationError = ValidateStudent(updated);
        if (validationError is not null)
            return (false, validationError);

        var id = updated.Id.Trim();

        if (!string.Equals(existing.Id, id, StringComparison.OrdinalIgnoreCase) &&
            _students.Any(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase)))
        {
            return (false, $"A student with ID \"{id}\" already exists.");
        }

        existing.Id = id;
        existing.FirstName = updated.FirstName.Trim();
        existing.LastName = updated.LastName.Trim();
        existing.PhoneNumber = updated.PhoneNumber.Trim();
        existing.Email = updated.Email.Trim();
        existing.IsActive = updated.IsActive;

        Save();
        return (true, null);
    }

    public bool SetStatus(string id, bool isActive)
    {
        var existing = _students.FirstOrDefault(s =>
            string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase));

        if (existing is null)
            return false;

        existing.IsActive = isActive;
        Save();
        return true;
    }

    public bool DeleteStudent(string id)
    {
        var existing = _students.FirstOrDefault(s =>
            string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase));

        if (existing is null)
            return false;

        _students.Remove(existing);
        Save();
        return true;
    }

    private static string? ValidateStudent(StudentRecord student)
    {
        if (string.IsNullOrWhiteSpace(student.Id))
            return "Please enter a student ID.";

        if (string.IsNullOrWhiteSpace(student.FirstName))
            return "Please enter the student's first name.";

        if (string.IsNullOrWhiteSpace(student.LastName))
            return "Please enter the student's last name.";

        var phone = student.PhoneNumber.Trim();
        if (phone.Length != 10 || !phone.All(char.IsAsciiDigit))
            return "Phone number must be exactly 10 digits with no letters or symbols.";

        var email = student.Email.Trim();
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return "Email ID must contain '@'.";

        return null;
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(_storagePath))
                return;

            var json = File.ReadAllText(_storagePath);
            var loaded = JsonSerializer.Deserialize<List<StudentRecord>>(json, JsonOptions);
            if (loaded is not null)
            {
                _students.Clear();
                _students.AddRange(loaded);
            }
        }
        catch
        {
            _students.Clear();
        }
    }

    private void Save()
    {
        var directory = Path.GetDirectoryName(_storagePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(_students, JsonOptions);
        File.WriteAllText(_storagePath, json);
    }
}
