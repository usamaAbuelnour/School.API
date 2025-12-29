using School.API.Models.Domain;
using System.ComponentModel.DataAnnotations;

namespace School.API.Models.DTO.StudentDTOs
{
  public class UpdateStudentDTO
  {
    public string? Name { get; set; }

    [Range(6, 100)]
    public int? Age { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? RegisteredAt { get; set; }

    public string? Address_City { get; set; }
    public string? Address_Street { get; set; }
    public int[]? CoursesIds { get; set; }
  }
}
