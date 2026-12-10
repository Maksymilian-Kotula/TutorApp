namespace TutorApp.Core.Entities;

public class Student
{
    public int Id {get; set;}
    public string FullName {get;set;}  = string.Empty;
    public string SchoolLevel {get;set;} = string.Empty;
    public decimal DefaultHourlyRate {get;set;}
    public int LessonsPerWeek {get;set;}
    public string? Notes {get;set;}
    public bool IsActive {get;set;} = true;

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}