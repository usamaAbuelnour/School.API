using Microsoft.EntityFrameworkCore;

namespace School.API.Models.Domain
{
  public class Student
  {
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public bool IsActive { get; set; }
    public DateTime? RegisteredAt { get; set; }
    public string? Address_City { get; set; }
    public string? Address_Street { get; set; }

    public ICollection<Course> Courses { get; set; } = [];
  }

}
