using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDepartmentCourse.Models;
using StudentDepartmentCourse.Api.DTOs;

namespace StudentDepartmentCourse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly StudentSystemDbContext _context;

    public CoursesController(StudentSystemDbContext context)
    {
        _context = context;
    }

    // GET: api/courses
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses()
    {
        var courses = await _context.Courses
            .Include(c => c.Department)
            .Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                Credits = c.Credits,
                DepartmentId = c.DepartmentId,
                Department = c.Department != null ? new DepartmentSummaryDto
                {
                    DepartmentId = c.Department.DepartmentId,
                    DepartmentName = c.Department.DepartmentName
                } : null
            })
            .ToListAsync();

        return Ok(courses);
    }

    // GET: api/courses/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Department)
            .FirstOrDefaultAsync(c => c.CourseId == id);

        if (course == null)
        {
            return NotFound();
        }

        var dto = new CourseDto
        {
            CourseId = course.CourseId,
            CourseName = course.CourseName,
            Credits = course.Credits,
            DepartmentId = course.DepartmentId,
            Department = course.Department != null ? new DepartmentSummaryDto
            {
                DepartmentId = course.Department.DepartmentId,
                DepartmentName = course.Department.DepartmentName
            } : null
        };

        return Ok(dto);
    }

    // POST: api/courses
    [HttpPost]
    public async Task<ActionResult<CourseDto>> CreateCourse(CreateCourseDto createDto)
    {
        if (createDto.DepartmentId.HasValue)
        {
            var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == createDto.DepartmentId.Value);
            if (!deptExists)
            {
                return BadRequest("Department not found.");
            }
        }

        var course = new Course
        {
            CourseName = createDto.CourseName,
            Credits = createDto.Credits,
            DepartmentId = createDto.DepartmentId
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        if (course.DepartmentId.HasValue)
        {
            await _context.Entry(course).Reference(c => c.Department).LoadAsync();
        }

        var dto = new CourseDto
        {
            CourseId = course.CourseId,
            CourseName = course.CourseName,
            Credits = course.Credits,
            DepartmentId = course.DepartmentId,
            Department = course.Department != null ? new DepartmentSummaryDto
            {
                DepartmentId = course.Department.DepartmentId,
                DepartmentName = course.Department.DepartmentName
            } : null
        };

        return CreatedAtAction(nameof(GetCourse), new { id = course.CourseId }, dto);
    }

    // PUT: api/courses/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCourse(int id, CreateCourseDto updateDto)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }

        if (updateDto.DepartmentId.HasValue)
        {
            var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == updateDto.DepartmentId.Value);
            if (!deptExists)
            {
                return BadRequest("Department not found.");
            }
        }

        course.CourseName = updateDto.CourseName;
        course.Credits = updateDto.Credits;
        course.DepartmentId = updateDto.DepartmentId;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CourseExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // PUT: api/courses/5/department/2
    [HttpPut("{id}/department/{departmentId}")]
    public async Task<IActionResult> AssignDepartment(int id, int departmentId)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound("Course not found.");
        }

        var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == departmentId);
        if (!deptExists)
        {
            return BadRequest("Department not found.");
        }

        course.DepartmentId = departmentId;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/courses/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CourseExists(int id)
    {
        return _context.Courses.Any(e => e.CourseId == id);
    }
}
