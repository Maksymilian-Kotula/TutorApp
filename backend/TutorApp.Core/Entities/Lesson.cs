namespace TutorApp.Core.Entities;

public class Lesson
{
    public int Id {get; set;}
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public DateTime StartLesson {get; set;}
    public int DurationMinutes {get; set;} = 60;
    
    public bool IsPaid { get; set; }= false;
    public string? Topic {get; set;}
    public string? Notes {get; set;}
    public LessonStatus StatusLesson {get; set;} = LessonStatus.Scheduled;
    public decimal Price {get; set;}
    public Homework? Homework { get; set; }
}