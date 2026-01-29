namespace BlazorCourseWApp.Entities.Dtos.StudentDtos;

public class CreateStudentDto
{
    public string FullName { get; set; }
    public string ? Email { get; set; }
    public int CourseId { get; set; }
}