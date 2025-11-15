using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EduPath.Services;
using EduPath.DTOs;

namespace EduPath.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class CoursesController : ControllerBase
	{
		private readonly ICourseService _courseService;

		public CoursesController(ICourseService courseService)
		{
			_courseService = courseService;
		}

		[HttpGet]
		[AllowAnonymous]
		public async Task<IActionResult> GetAll()
		{
			var courses = await _courseService.GetAllAsync();
			return Ok(courses);
		}

		[HttpGet("{id}")]
		[AllowAnonymous]
		public async Task<IActionResult> GetById(int id)
		{
			var course = await _courseService.GetByIdAsync(id);
			if (course == null) return NotFound();
			return Ok(course);
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Instructor")]
		public async Task<IActionResult> Create([FromBody] CreateCourseDto dto)
		{
			if (!ModelState.IsValid) return BadRequest(ModelState);
			var created = await _courseService.CreateAsync(dto);
			if (created == null) return BadRequest("Unable to create course");
			return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Instructor")]
		public async Task<IActionResult> Update(int id, [FromBody] CreateCourseDto dto)
		{
			if (!ModelState.IsValid) return BadRequest(ModelState);
			var updated = await _courseService.UpdateAsync(id, dto);
			if (updated == null) return NotFound();
			return Ok(updated);
		}

		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin,Instructor")]
		public async Task<IActionResult> Delete(int id)
		{
			var deleted = await _courseService.DeleteAsync(id);
			if (!deleted) return NotFound();
			return NoContent();
		}
	}
}

