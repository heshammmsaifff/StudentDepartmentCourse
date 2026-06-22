using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDepartmentCourse.Models;
using StudentDepartmentCourse.Api.DTOs;

namespace StudentDepartmentCourse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly StudentSystemDbContext _context;

    public DepartmentsController(StudentSystemDbContext context)
    {
        _context = context;
    }

    // GET: api/departments
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepartmentSummaryDto>>> GetDepartments()
    {
        var departments = await _context.Departments
            .Select(d => new DepartmentSummaryDto
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName
            })
            .ToListAsync();

        return Ok(departments);
    }

    // GET: api/departments/5
    [HttpGet("{id}")]
    public async Task<ActionResult<DepartmentDto>> GetDepartment(int id)
    {
        var department = await _context.Departments
            .Include(d => d.Courses)
            .FirstOrDefaultAsync(d => d.DepartmentId == id);

        if (department == null)
        {
            return NotFound();
        }

        var detailsDto = new DepartmentDto
        {
            DepartmentId = department.DepartmentId,
            DepartmentName = department.DepartmentName,
            Courses = department.Courses.Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                Credits = c.Credits,
                DepartmentId = c.DepartmentId
            }).ToList()
        };

        return Ok(detailsDto);
    }

    // GET: api/departments/5/courses
    [HttpGet("{id}/courses")]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetDepartmentCourses(int id)
    {
        var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == id);
        if (!deptExists)
        {
            return NotFound("Department not found.");
        }

        var courses = await _context.Courses
            .Where(c => c.DepartmentId == id)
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

    // POST: api/departments
    [HttpPost]
    public async Task<ActionResult<DepartmentSummaryDto>> CreateDepartment(CreateDepartmentDto createDto)
    {
        var department = new Department
        {
            DepartmentName = createDto.DepartmentName
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        var dto = new DepartmentSummaryDto
        {
            DepartmentId = department.DepartmentId,
            DepartmentName = department.DepartmentName
        };

        return CreatedAtAction(nameof(GetDepartment), new { id = department.DepartmentId }, dto);
    }

    // PUT: api/departments/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDepartment(int id, CreateDepartmentDto updateDto)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound();
        }

        department.DepartmentName = updateDto.DepartmentName;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!DepartmentExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/departments/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound();
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool DepartmentExists(int id)
    {
        return _context.Departments.Any(e => e.DepartmentId == id);
    }
}
