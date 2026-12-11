using Microsoft.EntityFrameworkCore;
using TutorApp.Core.Entities;

namespace TutorApp.Infrastructure.Data;

public class AppDbContext : DbContext
{
    // Konstruktor przyjmuje ustawienia (np. ścieżkę do pliku SQLite) z pliku Program.cs
    // i przekazuje je wyżej do bazowej klasy DbContext
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Każda właściwość DbSet odpowiada jednej tabeli w bazie danych
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Homework> Homeworks => Set<Homework>();
}