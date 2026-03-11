using System.Text;
using SystemLosowania.Models;

namespace SystemLosowania.Services;

public class ClassStorageService
{
    private readonly string _filePath;

    public ClassStorageService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "classes.txt");
    }

    public async Task<List<SchoolClass>> LoadAsync()
    {
        if (!File.Exists(_filePath))
            return new();

        var lines = await File.ReadAllLinesAsync(_filePath);
        var result = new List<SchoolClass>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split('|');

            var schoolClass = new SchoolClass
            {
                ClassName = parts.Length > 0 ? parts[0] : "",
                LuckyNumber = parts.Length > 1 && int.TryParse(parts[1], out var lucky) ? lucky : 0,
                LuckyNumberDate = parts.Length > 2 && DateTime.TryParse(parts[2], out var date) ? date : DateTime.MinValue
            };

            if (parts.Length > 3)
            {
                var studentsRaw = parts[3].Split(';');

                foreach (var s in studentsRaw)
                {
                    if (string.IsNullOrWhiteSpace(s)) continue;

                    var sp = s.Split(',');

                    var student = new Student
                    {
                        Name = sp.Length > 0 ? sp[0] : "",
                        IsPresent = sp.Length > 1 && sp[1] == "1"
                    };

                    schoolClass.Students.Add(student);
                }
            }

            
            result.Add(schoolClass);
        }

        return result;
    }

    public async Task SaveAsync(List<SchoolClass> classes)
    {
        var lines = new List<string>();

        foreach (var c in classes)
        {
            var studentsPart = string.Join(";",
                c.Students.Select(s =>
                    $"{s.Name},{(s.IsPresent ? 1 : 0)}"));

            lines.Add($"{c.ClassName}|{c.LuckyNumber}|{c.LuckyNumberDate:yyyy-MM-dd}|{studentsPart}");
        }

        await File.WriteAllLinesAsync(_filePath, lines);
    }
}