using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using School.API.Data;
using School.API.Models.DTO.CourseDTOs;
using School.API.Models.DTO.StudentDTOs;
using School.API.Services;

namespace School.API.Controllers
{
  [ApiController]
  [Route("api/v1/[controller]")]
  [Authorize]

  public class StudentsController(StudentsService studentsService, IMapper mapper, SchoolDbContext schoolDbContext) : ControllerBase
  {
    private readonly StudentsService _studentsService = studentsService;
    private readonly IMapper _mapper = mapper;

    private readonly SchoolDbContext _schoolDbContext = schoolDbContext;


    [HttpGet]
    public async Task<IActionResult> GetAll() =>
       Ok(await _studentsService.GetAllAsync());




    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
      var student = await _studentsService.GetByIdAsync(id);

      if (student is null) return NotFound();

      return Ok(student);
    }




    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentDTO createStudentDTO)
    {
      var studentToCreate = await _studentsService.CreateAsync(createStudentDTO);


      return CreatedAtAction(
        nameof(GetById),
        new { id = studentToCreate.Id },
        studentToCreate);
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutUpdate(CreateStudentDTO createStudentDTO, int id)
    {
      var studentToUpdate = await _studentsService.PutUpdateAsync(createStudentDTO, id);
      if (studentToUpdate is null) return NotFound();

      return Ok(studentToUpdate);
    }



    [HttpPatch("{id:int}")]
    public async Task<IActionResult> PatchUpdate(JsonPatchDocument<UpdateStudentDTO> patchDoc, int id)
    {
      var studentToUpdate = await _schoolDbContext.Students.Include(s => s.Courses).FirstOrDefaultAsync(s => s.Id == id);

      if (studentToUpdate is null) return NotFound();

      var forbiddenNullProps = new[] { "/Age", "/IsActive" }.Select(p => p.ToLower()).ToArray();

      foreach (var op in patchDoc.Operations)
      {
        if (forbiddenNullProps.Contains(op.path.ToLower()) && op.value is null)
          return BadRequest($"{op.path.TrimStart('/')} cannot be null");
      }

      var studentDTO = _mapper.Map<UpdateStudentDTO>(studentToUpdate);


      patchDoc.ApplyTo(studentDTO, ModelState);

      TryValidateModel(studentDTO);

      if (!ModelState.IsValid)
        return ValidationProblem(ModelState);

      _mapper.Map(studentDTO, studentToUpdate);

      if (studentDTO.CoursesIds is not null)
        studentToUpdate.Courses = await _studentsService.GetCourseList(studentDTO.CoursesIds);

      await _schoolDbContext.SaveChangesAsync();

      return Ok(_mapper.Map<StudentDTO>(studentToUpdate));
    }

    [HttpDelete("{id:int}")]
    [AllowAnonymous]
    [Authorize(Roles = "SuperAdmin, Admin")]

    public async Task<IActionResult> Delete(int id)
    {
      var studentToDelete = await _studentsService.DeleteAsync(id);
      if (studentToDelete is null) return NotFound();

      return Ok(studentToDelete);
    }
  }
}
