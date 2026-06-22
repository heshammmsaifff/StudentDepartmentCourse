using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDepartmentCourse.Models;
using StudentDepartmentCourse.Api.DTOs;

namespace StudentDepartmentCourse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly StudentSystemDbContext _context;

    public StudentsController(StudentSystemDbContext context)
    {
        _context = context;
    }

    // GET: api/students
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
    {
        var students = await _context.Students
            .Include(s => s.Department)
            .Select(s => new StudentDto
            {
                StudentId = s.StudentId,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                DepartmentId = s.DepartmentId,
                Department = s.Department != null ? new DepartmentSummaryDto
                {
                    DepartmentId = s.Department.DepartmentId,
                    DepartmentName = s.Department.DepartmentName
                } : null
            })
            .ToListAsync();

        return Ok(students);
    }

    // GET: api/students/5
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentDto>> GetStudent(int id)
    {
        var student = await _context.Students
            .Include(s => s.Department)
            .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
            .FirstOrDefaultAsync(s => s.StudentId == id);

        if (student == null)
        {
            return NotFound();
        }

        var studentDto = new StudentDto
        {
            StudentId = student.StudentId,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Email = student.Email,
            DepartmentId = student.DepartmentId,
            Department = student.Department != null ? new DepartmentSummaryDto
            {
                DepartmentId = student.Department.DepartmentId,
                DepartmentName = student.Department.DepartmentName
            } : null,
            Courses = student.StudentCourses.Select(sc => new StudentCourseDto
            {
                CourseId = sc.CourseId,
                CourseName = sc.Course.CourseName,
                Credits = sc.Course.Credits,
                Grade = sc.Grade
            }).ToList()
        };

        return Ok(studentDto);
    }

    // POST: api/students
    [HttpPost]
    public async Task<ActionResult<StudentDto>> CreateStudent(CreateStudentDto createDto)
    {
        if (createDto.DepartmentId.HasValue)
        {
            var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == createDto.DepartmentId.Value);
            if (!deptExists)
            {
                return BadRequest($"Department with ID {createDto.DepartmentId.Value} does not exist.");
            }
        }

        var student = new Student
        {
            FirstName = createDto.FirstName,
            LastName = createDto.LastName,
            Email = createDto.Email,
            DepartmentId = createDto.DepartmentId
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        if (student.DepartmentId.HasValue)
        {
            await _context.Entry(student).Reference(s => s.Department).LoadAsync();
        }

        var dto = new StudentDto
        {
            StudentId = student.StudentId,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Email = student.Email,
            DepartmentId = student.DepartmentId,
            Department = student.Department != null ? new DepartmentSummaryDto
            {
                DepartmentId = student.Department.DepartmentId,
                DepartmentName = student.Department.DepartmentName
            } : null
        };

        return CreatedAtAction(nameof(GetStudent), new { id = student.StudentId }, dto);
    }

    // PUT: api/students/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto updateDto)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        if (updateDto.DepartmentId.HasValue)
        {
            var deptExists = await _context.Departments.AnyAsync(d => d.DepartmentId == updateDto.DepartmentId.Value);
            if (!deptExists)
            {
                return BadRequest($"Department with ID {updateDto.DepartmentId.Value} does not exist.");
            }
        }

        student.FirstName = updateDto.FirstName;
        student.LastName = updateDto.LastName;
        student.Email = updateDto.Email;
        student.DepartmentId = updateDto.DepartmentId;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StudentExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/students/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/students/5/enroll
    [HttpPost("{id}/enroll")]
    public async Task<IActionResult> EnrollStudent(int id, EnrollStudentDto enrollDto)
    {
        var studentExists = await _context.Students.AnyAsync(s => s.StudentId == id);
        if (!studentExists)
        {
            return NotFound("Student not found.");
        }

        var courseExists = await _context.Courses.AnyAsync(c => c.CourseId == enrollDto.CourseId);
        if (!courseExists)
        {
            return BadRequest("Course not found.");
        }

        var enrollment = await _context.StudentCourses
            .FirstOrDefaultAsync(sc => sc.StudentId == id && sc.CourseId == enrollDto.CourseId);

        if (enrollment != null)
        {
            enrollment.Grade = enrollDto.Grade;
        }
        else
        {
            enrollment = new StudentCourse
            {
                StudentId = id,
                CourseId = enrollDto.CourseId,
                Grade = enrollDto.Grade
            };
            _context.StudentCourses.Add(enrollment);
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // PUT: api/students/5/courses/{courseId}/grade
    [HttpPut("{id}/courses/{courseId}/grade")]
    public async Task<IActionResult> UpdateStudentGrade(int id, int courseId, UpdateGradeDto gradeDto)
    {
        var enrollment = await _context.StudentCourses
            .FirstOrDefaultAsync(sc => sc.StudentId == id && sc.CourseId == courseId);

        if (enrollment == null)
        {
            return NotFound("Enrollment not found.");
        }

        enrollment.Grade = gradeDto.Grade;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // GET: api/students/5/reportcard
    [HttpGet("{id}/reportcard")]
    public async Task<ActionResult<IEnumerable<StudentCourseDto>>> GetReportCard(int id)
    {
        var studentExists = await _context.Students.AnyAsync(s => s.StudentId == id);
        if (!studentExists)
        {
            return NotFound("Student not found.");
        }

        var reportCard = await _context.StudentCourses
            .Where(sc => sc.StudentId == id)
            .Select(sc => new StudentCourseDto
            {
                CourseId = sc.CourseId,
                CourseName = sc.Course.CourseName,
                Credits = sc.Course.Credits,
                Grade = sc.Grade
            })
            .ToListAsync();

        return Ok(reportCard);
    }

    private bool StudentExists(int id)
    {
        return _context.Students.Any(e => e.StudentId == id);
    }
}
