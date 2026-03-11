using SystemLosowania.Models;

namespace SystemLosowania.Services;

public class RandomPickerService
{
    private readonly Random _random = new();

    public void EnsureDailyLuckyNumber(SchoolClass schoolClass)
    {

        if (schoolClass.LuckyNumberDate.Date != DateTime.Today)
        {
            schoolClass.LuckyNumber = _random.Next(1, 31);
            schoolClass.LuckyNumberDate = DateTime.Today;
        }
    }

    public Student? PickRandomStudent(SchoolClass schoolClass)
    {
        EnsureDailyLuckyNumber(schoolClass);

        
        var available = schoolClass.Students
            .Where(s => s.IsPresent)
            .Where(s => s.Cooldown == 0)
            .Where(s => schoolClass.Students.IndexOf(s) + 1 != schoolClass.LuckyNumber)
            .ToList();

        
        if (!available.Any())
            return null;

       
        var picked = available[_random.Next(available.Count)];

        
        foreach (var s in schoolClass.Students.Where(s => s.Cooldown > 0))
        {
            s.Cooldown--;
        }

        
        picked.Cooldown = 3;

        return picked;
    }
}