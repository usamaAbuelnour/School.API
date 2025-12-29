using School.API.Models.DTO.CourseDTOs;

namespace School.API.Models.DTO.StudentDTOs
{
  public class StudentDTO
  {
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public bool IsActive { get; set; }
    public DateTime? RegisteredAt { get; set; }
    public string? Address_City { get; set; }
    public string? Address_Street { get; set; }

    public ICollection<CourseDTO> Courses { get; set; } = [];
  }
}
