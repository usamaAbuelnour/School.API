using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.API.Models.DTO.CourseDTOs;
using School.API.Services;

namespace School.API.Controllers
{
  [ApiController]
  [Route("api/v1/[controller]")]
  public class CoursesController(CoursesService coursesService) : ControllerBase
  {
    private readonly CoursesService _coursesService = coursesService;


    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll()
    {
      var courses = await _coursesService.GetAllAsync();
      return Ok(courses);
    }

    [HttpGet("{id:int}")]
    [Authorize]

    public async Task<IActionResult> GetById(int id)
    {
      var course = await _coursesService.GetByIdAsync(id);

      if (course is null) return NotFound();

      return Ok(course);
    }


    [HttpPost]
    [Authorize(Roles = "SuperAdmin, Admin")]

    public async Task<IActionResult> Create(CreateCourseDTO createCourseDTO)
    {
      var courseToCreate = await _coursesService.CreateAsync(createCourseDTO);

      return CreatedAtAction(nameof(GetById), new { id = courseToCreate.Id }, courseToCreate);

    }


    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin, Admin")]

    public async Task<IActionResult> Update(CreateCourseDTO createCourseDTO, int id)
    {
      var courseToUpdate = await _coursesService.UpdateAsync(createCourseDTO, id);

      if (courseToUpdate is null) return NotFound();

      return Ok(courseToUpdate);
    }


    [HttpDelete("{id:int}")]
    [Authorize(Roles = "SuperAdmin, Admin")]

    public async Task<IActionResult> Delete(int id)
    {
      var courseToDelete = await _coursesService.DeleteAsync(id);

      if (courseToDelete is null) return NotFound();

      return Ok(courseToDelete);
    }
  }
}
