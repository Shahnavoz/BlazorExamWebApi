using BlazorCourseWApp.Entities;
using BlazorCourseWApp.Entities.Dtos;

namespace BlazorCourseWApp.Services;

public interface ICourseService
{
    Task<List<Course>> GetCourses();

    Task<Course?> GetCourse(int id);

    Task CreateCourse(CreateCourseDto dto);

    Task UpdateCourse(int id, Course dto);

    Task DeleteCourse(int id);
}