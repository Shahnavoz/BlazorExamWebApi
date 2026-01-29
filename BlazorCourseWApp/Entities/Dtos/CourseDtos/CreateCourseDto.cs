namespace BlazorCourseWApp.Entities.Dtos;

public class CreateCourseDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Level { get; set; }
    public double? DurationHours { get; set; }
}