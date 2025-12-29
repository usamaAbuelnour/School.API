using AutoMapper;
using School.API.Models.Domain;
using School.API.Models.DTO.StudentDTOs;

namespace School.API.Mappings
{
  public class StudentProfile : Profile
  {
    public StudentProfile()
    {
      CreateMap<CreateStudentDTO, Student>();
      CreateMap<Student, StudentDTO>().ReverseMap();
      CreateMap<Student, UpdateStudentDTO>().ReverseMap();
      CreateMap<Student, UpdateStudentDTO>().ForMember(dest => dest.CoursesIds, opts => opts.MapFrom(src => src.Courses.Select(course => course.Id).ToArray()));
    }
  }
}
