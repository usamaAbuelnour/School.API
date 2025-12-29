using AutoMapper;
using School.API.Models.Domain;
using School.API.Models.DTO.CourseDTOs;

namespace School.API.Mappings
{
  public class CourseProfile : Profile
  {
    public CourseProfile()
    {
      CreateMap<Course, CourseDTO>().ReverseMap();
      CreateMap<CreateCourseDTO, Course>().ReverseMap();
    }
  }
}
