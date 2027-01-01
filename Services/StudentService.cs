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
    public string Programme { get; set; } = string.Empty;
    public string Semester { get; set; } = string.Empty;
    public List<string> Subjects { get; set; } = new();
    public string Grade { get; set; } = string.Empty;
    public double? MarksPercentage { get; set; }
    public bool IsActive { get; set; } = true;

    public string FullName => $"{FirstName} {LastName}".Trim();

    public StudentRecord Clone() => new()
    {
        Id = Id,
        FirstName = FirstName,
        LastName = LastName,
        PhoneNumber = PhoneNumber,
        Email = Email,
        Programme = Programme,
        Semester = Semester,
        Subjects = Subjects is null ? new List<string>() : new List<string>(Subjects),
        Grade = Grade,
        MarksPercentage = MarksPercentage,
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
    private readonly string _seedMarkerPath = Path.Combine(FileSystem.AppDataDirectory, "students_seeded_v3.flag");
    private readonly List<StudentRecord> _students = new();

    public static readonly string[] AvailableSemesters =
    {
        "Semester 1",
        "Semester 2",
        "Semester 3",
        "Semester 4",
        "Semester 5",
        "Semester 6",
        "Semester 7",
        "Semester 8"
    };

    public static readonly string[] AvailableGrades =
    {
        "A+", "A", "B+", "B", "C+", "C", "D", "F"
    };

    public static readonly string[] AvailableSubjects =
    {
        "Programming",
        "Database Systems",
        "Web Development",
        "Data Structures",
        "Networking",
        "Software Engineering",
        "Mathematics",
        "UI/UX Design"
    };

    public IReadOnlyList<StudentRecord> Students => _students;

    public static string CalculateGradeFromMarks(double? marks) => marks switch
    {
        null => string.Empty,
        >= 90 => "A+",
        >= 80 => "A",
        >= 75 => "B+",
        >= 70 => "B",
        >= 60 => "C+",
        >= 50 => "C",
        >= 40 => "D",
        _ => "F"
    };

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

        var marks = student.MarksPercentage;
        _students.Add(new StudentRecord
        {
            Id = id,
            FirstName = student.FirstName.Trim(),
            LastName = student.LastName.Trim(),
            PhoneNumber = student.PhoneNumber.Trim(),
            Email = student.Email.Trim(),
            Programme = student.Programme.Trim(),
            Semester = student.Semester.Trim(),
            Subjects = (student.Subjects ?? new List<string>())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList(),
            MarksPercentage = marks,
            Grade = marks.HasValue ? CalculateGradeFromMarks(marks) : student.Grade.Trim(),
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
        existing.Programme = updated.Programme.Trim();
        existing.Semester = updated.Semester.Trim();
        existing.Subjects = (updated.Subjects ?? new List<string>())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        existing.MarksPercentage = updated.MarksPercentage;
        existing.Grade = updated.MarksPercentage.HasValue
            ? CalculateGradeFromMarks(updated.MarksPercentage)
            : string.Empty;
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

        if (student.MarksPercentage is < 0 or > 100)
            return "Marks (%) must be between 0 and 100.";

        return null;
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(_seedMarkerPath))
            {
                SeedDefaultStudents();
                return;
            }

            if (!File.Exists(_storagePath))
                return;

            var json = File.ReadAllText(_storagePath);
            var loaded = JsonSerializer.Deserialize<List<StudentRecord>>(json, JsonOptions);
            if (loaded is not null)
            {
                foreach (var student in loaded)
                {
                    student.Subjects ??= new List<string>();
                    student.Programme ??= string.Empty;
                    student.Semester ??= string.Empty;
                    student.Grade = student.MarksPercentage.HasValue
                        ? CalculateGradeFromMarks(student.MarksPercentage)
                        : (student.Grade ?? string.Empty);
                }

                _students.Clear();
                _students.AddRange(loaded);
            }
        }
        catch
        {
            _students.Clear();
        }
    }

    private void SeedDefaultStudents()
    {
        _students.Clear();
        _students.AddRange(CreateDefaultStudents());

        Save();

        var directory = Path.GetDirectoryName(_seedMarkerPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllText(_seedMarkerPath, "seeded");
    }

    private static List<StudentRecord> CreateDefaultStudents()
    {
        static StudentRecord Make(
            string id,
            string firstName,
            string lastName,
            string phone,
            string email,
            string programme,
            string semester,
            double marks,
            bool isActive,
            params string[] subjects) => new()
            {
                Id = id,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phone,
                Email = email,
                Programme = programme,
                Semester = semester,
                MarksPercentage = marks,
                Grade = CalculateGradeFromMarks(marks),
                IsActive = isActive,
                Subjects = subjects.ToList()
            };

        var students = new List<StudentRecord>
        {
            Make("STU-001", "Aarav", "Sharma", "9841001001", "aarav.sharma@student.edu", "BSc Computing", "Semester 1", 92.5, true, "Programming", "Mathematics", "Web Development", "UI/UX Design"),
            Make("STU-002", "Priya", "Karki", "9841001002", "priya.karki@student.edu", "BSc Computing", "Semester 2", 86.0, true, "Programming", "Database Systems", "Data Structures", "Mathematics"),
            Make("STU-003", "Rohan", "Thapa", "9841001003", "rohan.thapa@student.edu", "BIT", "Semester 3", 77.5, true, "Web Development", "Database Systems", "Networking", "Software Engineering"),
            Make("STU-004", "Sita", "Adhikari", "9841001004", "sita.adhikari@student.edu", "BSc Cybersecurity", "Semester 4", 82.0, true, "Networking", "Database Systems", "Programming", "Data Structures"),
            Make("STU-005", "Bikash", "Gurung", "9841001005", "bikash.gurung@student.edu", "BSc Computing", "Semester 5", 64.5, true, "Software Engineering", "Web Development", "UI/UX Design"),
            Make("STU-006", "Ananya", "Poudel", "9841001006", "ananya.poudel@student.edu", "BSc Data Science", "Semester 6", 94.0, true, "Mathematics", "Data Structures", "Database Systems", "Programming"),
            Make("STU-007", "Kiran", "Magar", "9841001007", "kiran.magar@student.edu", "BIT", "Semester 2", 55.0, false, "Programming", "Networking", "Mathematics"),
            Make("STU-008", "Nisha", "Rai", "9841001008", "nisha.rai@student.edu", "BSc Computing", "Semester 3", 73.0, true, "UI/UX Design", "Web Development", "Software Engineering", "Database Systems"),
            Make("STU-009", "Sagar", "Tamang", "9841001009", "sagar.tamang@student.edu", "BSc Cybersecurity", "Semester 5", 46.5, false, "Networking", "Programming", "Data Structures"),
            Make("STU-010", "Maya", "Bhattarai", "9841001010", "maya.bhattarai@student.edu", "BSc Data Science", "Semester 4", 88.5, true, "Mathematics", "Database Systems", "Programming", "Software Engineering"),
            Make("STU-011", "Dipesh", "Joshi", "9841001011", "dipesh.joshi@student.edu", "BSc Computing", "Semester 7", 79.0, true, "Software Engineering", "Web Development", "Database Systems", "UI/UX Design"),
            Make("STU-012", "Kabita", "Shrestha", "9841001012", "kabita.shrestha@student.edu", "BIT", "Semester 1", 91.0, true, "Programming", "Web Development", "Mathematics", "UI/UX Design"),
            Make("STU-013", "Niraj", "Pandey", "9841001013", "niraj.pandey@student.edu", "BSc Cybersecurity", "Semester 6", 68.0, true, "Networking", "Software Engineering", "Database Systems"),
            Make("STU-014", "Sunita", "Rana", "9841001014", "sunita.rana@student.edu", "BSc Computing", "Semester 8", 84.5, true, "Software Engineering", "Data Structures", "Web Development", "UI/UX Design"),
            Make("STU-015", "Prakash", "Lama", "9841001015", "prakash.lama@student.edu", "BIT", "Semester 4", 36.0, false, "Programming", "Networking", "Mathematics"),
            Make("STU-016", "Kritika", "Ghimire", "9841001016", "kritika.ghimire@student.edu", "BSc Data Science", "Semester 5", 90.5, true, "Mathematics", "Data Structures", "Programming", "Database Systems"),
            Make("STU-017", "Arjun", "Basnet", "9841001017", "arjun.basnet@student.edu", "BSc Computing", "Semester 3", 71.5, true, "Programming", "Web Development", "UI/UX Design", "Database Systems"),
            Make("STU-018", "Pooja", "Regmi", "9841001018", "pooja.regmi@student.edu", "BSc Cybersecurity", "Semester 2", 62.0, true, "Networking", "Programming", "Mathematics"),
            Make("STU-019", "Sandesh", "KC", "9841001019", "sandesh.kc@student.edu", "BIT", "Semester 7", 76.0, true, "Software Engineering", "Networking", "Database Systems", "Web Development"),
            Make("STU-020", "Rina", "Neupane", "9841001020", "rina.neupane@student.edu", "BSc Data Science", "Semester 8", 83.0, true, "Data Structures", "Mathematics", "Database Systems", "Software Engineering"),
            Make("STU-021", "Manish", "Subedi", "9841001021", "manish.subedi@student.edu", "BSc Computing", "Semester 1", 58.5, true, "Programming", "Mathematics", "UI/UX Design"),
            Make("STU-022", "Asha", "Limbu", "9841001022", "asha.limbu@student.edu", "BIT", "Semester 5", 44.0, false, "Web Development", "Networking", "Database Systems"),
            Make("STU-023", "Bibek", "Acharya", "9841001023", "bibek.acharya@student.edu", "BSc Cybersecurity", "Semester 7", 89.0, true, "Networking", "Software Engineering", "Data Structures", "Programming"),
            Make("STU-024", "Srijana", "Bhandari", "9841001024", "srijana.bhandari@student.edu", "BSc Computing", "Semester 6", 95.5, true, "Programming", "Data Structures", "Software Engineering", "Web Development"),
            Make("STU-025", "Yuvraj", "Khanal", "9841001025", "yuvraj.khanal@student.edu", "BSc Data Science", "Semester 3", 67.5, true, "Mathematics", "Database Systems", "Programming"),
            Make("STU-026", "Shruti", "Maharjan", "9841001026", "shruti.maharjan@student.edu", "BIT", "Semester 8", 80.5, true, "UI/UX Design", "Web Development", "Software Engineering", "Database Systems"),
            Make("STU-027", "Ramesh", "Tharu", "9841001027", "ramesh.tharu@student.edu", "BSc Computing", "Semester 4", 52.0, false, "Programming", "Data Structures", "Networking"),
            Make("STU-028", "Diya", "Tuladhar", "9841001028", "diya.tuladhar@student.edu", "BSc Data Science", "Semester 2", 78.0, true, "Mathematics", "Programming", "Database Systems", "Data Structures"),
            Make("STU-029", "Suman", "Chaudhary", "9841001029", "suman.chaudhary@student.edu", "BSc Cybersecurity", "Semester 1", 70.0, true, "Networking", "Programming", "Mathematics"),
            Make("STU-030", "Sneha", "Baral", "9841001030", "sneha.baral@student.edu", "BSc Computing", "Semester 5", 87.0, false, "Web Development", "UI/UX Design", "Software Engineering", "Database Systems")
        };

        string[] firstNames =
        {
            "Aayush", "Abhishek", "Aditi", "Ajay", "Alina", "Amit", "Anil", "Anjali", "Ankit", "Anusha",
            "Ashish", "Asmita", "Ayusha", "Bimal", "Bina", "Binod", "Bishal", "Chandani", "Deepak", "Dikshya",
            "Dinesh", "Divya", "Ganga", "Gaurav", "Gita", "Hari", "Ishwor", "Janaki", "Jeevan", "Kalpana",
            "Kamal", "Karina", "Keshav", "Komal", "Laxmi", "Madan", "Mamata", "Meera", "Milan", "Nabin",
            "Namrata", "Narayan", "Neha", "Nikhil", "Nirmala", "Om", "Pankaj", "Parvati", "Pawan", "Prabin",
            "Prativa", "Pujan", "Rabin", "Rachana", "Rajesh", "Raju", "Rashmi", "Ritik", "Roshni", "Sabin",
            "Sabina", "Sachin", "Samikshya", "Samir", "Sangita", "Sanjay", "Santosh", "Sarita", "Saurav", "Shreya",
            "Shyam", "Smriti", "Soniya", "Subash", "Sujata", "Suman", "Suraj", "Sushma", "Tara", "Ujjwal"
        };

        string[] lastNames =
        {
            "Adhikari", "Acharya", "Baral", "Basnet", "Bhandari", "Bhatta", "Bhattarai", "Bista", "Bohara", "Chaudhary",
            "Dahal", "Devkota", "Dhakal", "Gaire", "Gautam", "Ghimire", "Gurung", "Hamal", "Joshi", "Karki",
            "KC", "Khadka", "Khanal", "Koirala", "Lama", "Lamichhane", "Limbu", "Magar", "Maharjan", "Mainali",
            "Mishra", "Nepal", "Neupane", "Oli", "Pandey", "Pant", "Pathak", "Pokhrel", "Poudel", "Pradhan",
            "Rai", "Rana", "Raut", "Regmi", "Rijal", "Sah", "Shakya", "Sharma", "Shrestha", "Silwal",
            "Subedi", "Tamang", "Tandukar", "Thapa", "Tharu", "Tiwari", "Tuladhar", "Upreti", "Wagle", "Yadav"
        };

        string[] programmes =
        {
            "BSc Computing",
            "BIT",
            "BSc Cybersecurity",
            "BSc Data Science",
            "BBA IT"
        };

        var rng = new Random(2026);
        var usedEmails = new HashSet<string>(
            students.Select(s => s.Email),
            StringComparer.OrdinalIgnoreCase);

        for (var i = 31; i <= 200; i++)
        {
            var first = firstNames[rng.Next(firstNames.Length)];
            var last = lastNames[rng.Next(lastNames.Length)];
            var baseEmail = $"{first}.{last}".ToLowerInvariant().Replace(" ", "");
            var email = $"{baseEmail}@student.edu";
            var suffix = 2;
            while (!usedEmails.Add(email))
            {
                email = $"{baseEmail}{suffix}@student.edu";
                suffix++;
            }

            var id = $"STU-{i:D3}";
            var phone = $"9841{i:D6}";
            var programme = programmes[rng.Next(programmes.Length)];
            var semester = AvailableSemesters[rng.Next(AvailableSemesters.Length)];

            // Spread marks realistically across the 35–98 range
            var bucket = rng.Next(100);
            double marks = bucket switch
            {
                < 12 => rng.Next(900, 991) / 10.0, // A+
                < 34 => rng.Next(800, 900) / 10.0, // A
                < 50 => rng.Next(750, 800) / 10.0, // B+
                < 66 => rng.Next(700, 750) / 10.0, // B
                < 80 => rng.Next(600, 700) / 10.0, // C+
                < 89 => rng.Next(500, 600) / 10.0, // C
                < 95 => rng.Next(400, 500) / 10.0, // D
                _ => rng.Next(280, 400) / 10.0     // F
            };

            var isActive = marks >= 45 && rng.Next(100) < 86 || (marks < 45 && rng.Next(100) < 25);

            var subjectCount = rng.Next(2, 6);
            var subjects = AvailableSubjects
                .OrderBy(_ => rng.Next())
                .Take(subjectCount)
                .ToArray();

            students.Add(Make(id, first, last, phone, email, programme, semester, marks, isActive, subjects));
        }

        return students;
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
