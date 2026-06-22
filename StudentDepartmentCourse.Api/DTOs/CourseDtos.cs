namespace StudentDepartmentCourse.Api.DTOs;

public class CourseDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = null!;
    public int Credits { get; set; }
    public int? DepartmentId { get; set; }
    public DepartmentSummaryDto? Department { get; set; }
}

public class CreateCourseDto
{
    public string CourseName { get; set; } = null!;
    public int Credits { get; set; }
    public int? DepartmentId { get; set; }
}
