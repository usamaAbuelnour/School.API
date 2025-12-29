using AutoMapper;
using Microsoft.EntityFrameworkCore;
using School.API.Data;
using School.API.Models.Domain;
using School.API.Models.DTO.StudentDTOs;

namespace School.API.Services
{
  public class StudentsService(SchoolDbContext schoolDbContext, IMapper mapper)
  {

    private readonly SchoolDbContext _schoolDbContext = schoolDbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<StudentDTO[]> GetAllAsync()
    {

      var students = await _schoolDbContext.Students.Include(s => s.Courses).ToArrayAsync();

      return _mapper.Map<StudentDTO[]>(students);
    }



    public async Task<StudentDTO?> GetByIdAsync(int id)
    {
      var student = await _schoolDbContext.Students.Include(s => s.Courses).FirstOrDefaultAsync(s => s.Id == id);

      if (student is null) return null;

      return _mapper.Map<StudentDTO>(student);
    }

    public async Task<StudentDTO> CreateAsync(CreateStudentDTO createStudentDTO)
    {
      var studentToCreate = _mapper.Map<Student>(createStudentDTO);

      studentToCreate.Courses = await GetCourseList(createStudentDTO.CoursesIds);


      await _schoolDbContext.Students.AddAsync(studentToCreate);
      await _schoolDbContext.SaveChangesAsync();


      return _mapper.Map<StudentDTO>(studentToCreate);

    }

    public async Task<StudentDTO?> PutUpdateAsync(CreateStudentDTO createStudentDTO, int id)
    {
      var studentToUpdate = await _schoolDbContext.Students.Include(s => s.Courses).FirstOrDefaultAsync(s => s.Id == id);
      if (studentToUpdate is null) return null;

      _mapper.Map(createStudentDTO, studentToUpdate);

      studentToUpdate.Courses = await GetCourseList(createStudentDTO.CoursesIds);

      return _mapper.Map<StudentDTO>(studentToUpdate);
    }

    public async Task<StudentDTO?> DeleteAsync(int id)
    {
      var studentToDelete = await _schoolDbContext.Students.FindAsync(id);
      if (studentToDelete is null) return null;

      _schoolDbContext.Students.Remove(studentToDelete);
      await _schoolDbContext.SaveChangesAsync();

      return _mapper.Map<StudentDTO>(studentToDelete);
    }


    public async Task<List<Course>> GetCourseList(int[] coursesIds)
    {
      if (coursesIds is not null && coursesIds.Length != 0)
        return await _schoolDbContext.Courses.Where(c => coursesIds.Contains(c.Id)).ToListAsync();

      return [];

    }

  }
}
