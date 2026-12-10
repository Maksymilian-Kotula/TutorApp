namespace TutorApp.Core.Entities;

public class Homework
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;
    public string? Notes {get;set;}
    public bool IsVerified {get;set;} = false;
    public string? Picture {get;set;}

}