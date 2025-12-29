using System.ComponentModel.DataAnnotations.Schema;

namespace School.API.Models.Domain
{
  public class Course
  {
    public int Id { get; set; }
    public string Name { get; set; }

    public ICollection<Student> Students { get; set; } = [];

  }

}
