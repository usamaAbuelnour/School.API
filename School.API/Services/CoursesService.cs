using AutoMapper;
using Microsoft.EntityFrameworkCore;
using School.API.Data;
using School.API.Models.Domain;
using School.API.Models.DTO.CourseDTOs;

namespace School.API.Services
{
  public class CoursesService(SchoolDbContext schoolDbContext, IMapper mapper)
  {
    private readonly SchoolDbContext _schoolDbContext = schoolDbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<CourseDTO[]> GetAllAsync()
    {
      var courses = await _schoolDbContext.Courses.ToArrayAsync();
      return _mapper.Map<CourseDTO[]>(courses);
    }

    public async Task<CourseDTO?> GetByIdAsync(int id)
    {
      var course = await _schoolDbContext.Courses.FindAsync(id);

      if (course is null) return null;

      return _mapper.Map<CourseDTO>(course);
    }

    public async Task<CourseDTO> CreateAsync(CreateCourseDTO createCourseDTO)
    {
      var courseToCreate = _mapper.Map<Course>(createCourseDTO);

      await _schoolDbContext.Courses.AddAsync(courseToCreate);
      await _schoolDbContext.SaveChangesAsync();

      return _mapper.Map<CourseDTO>(courseToCreate);
    }

    public async Task<CourseDTO?> UpdateAsync(CreateCourseDTO createCourseDTO, int id)
    {
      var courseToUpdate = await _schoolDbContext.Courses.FindAsync(id);

      if (courseToUpdate is null) return null;

      _mapper.Map(createCourseDTO, courseToUpdate);
      await _schoolDbContext.SaveChangesAsync();

      return _mapper.Map<CourseDTO>(courseToUpdate);
    }


    public async Task<CourseDTO?> DeleteAsync(int id)
    {
      var courseToDelete = await _schoolDbContext.Courses.FindAsync(id);

      if (courseToDelete is null) return null;

      _schoolDbContext.Courses.Remove(courseToDelete);
      await _schoolDbContext.SaveChangesAsync();

      return _mapper.Map<CourseDTO>(courseToDelete);

    }


  }
}
