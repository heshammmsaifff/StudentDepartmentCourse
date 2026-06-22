namespace StudentDepartmentCourse.Api.DTOs;

public class StudentCourseDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = null!;
    public int Credits { get; set; }
    public decimal? Grade { get; set; }
}

public class StudentDto
{
    public int StudentId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Email { get; set; }
    public int? DepartmentId { get; set; }
    public DepartmentSummaryDto? Department { get; set; }
    public List<StudentCourseDto> Courses { get; set; } = new();
}

public class CreateStudentDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Email { get; set; }
    public int? DepartmentId { get; set; }
}

public class UpdateStudentDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Email { get; set; }
    public int? DepartmentId { get; set; }
}

public class EnrollStudentDto
{
    public int CourseId { get; set; }
    public decimal? Grade { get; set; }
}

public class UpdateGradeDto
{
    public decimal? Grade { get; set; }
}
