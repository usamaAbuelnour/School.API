using Microsoft.EntityFrameworkCore;
using School.API.Models.Domain;

namespace School.API.Data
{
  public class SchoolDbContext
    (DbContextOptions<SchoolDbContext> options) : DbContext(options)
  {
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      Course[] courses =
        [
          new Course { Id = 1, Name = "Mathematics" },
          new Course { Id = 2, Name = "Physics" },
          new Course { Id = 3, Name = "Chemistry" },
          new Course { Id = 4, Name = "Computer Science" },
          new Course { Id = 5, Name = "History" }
        ];

      modelBuilder.Entity<Course>().HasData(courses);

    }

  }
}
