namespace StudentDepartmentCourse.Api.DTOs;

public class DepartmentSummaryDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = null!;
}

public class DepartmentDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = null!;
    public List<CourseDto> Courses { get; set; } = new();
}

public class CreateDepartmentDto
{
    public string DepartmentName { get; set; } = null!;
}
