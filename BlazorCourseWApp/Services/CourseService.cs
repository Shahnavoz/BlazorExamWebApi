using BlazorCourseWApp.Data;
using BlazorCourseWApp.Entities;
using BlazorCourseWApp.Entities.Dtos;
using Microsoft.EntityFrameworkCore;

namespace BlazorCourseWApp.Services;

public class CourseService : ICourseService
{
    private readonly ApplicationDbContext _context;

    public CourseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Course>> GetCourses()
    {
        return await _context.Courses.ToListAsync();
    }

    public async Task<Course?> GetCourse(int id)
    {
        return await _context.Courses
            .Where(c => c.Id == id)
            .Select(c => new Course
            {
                Title = c.Title,
                Level = c.Level,
                DurationHours = c.DurationHours
            })
            .FirstOrDefaultAsync();
    }

    public async Task CreateCourse(CreateCourseDto dto)
    {
        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            Level = dto.Level,
            DurationHours = dto.DurationHours
        };

        await _context.Courses.AddAsync(course);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCourse(int id, Course dto)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
        if (course is null) return;
        course.Title = dto.Title;
        course.Level = dto.Level;
        course.DurationHours = dto.DurationHours;
        _context.Courses.Update(course);
        await _context.SaveChangesAsync();
    }


   /* public async Task UpdateCourse(int id, UpdateCourseDto dto)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
        if (course is null) return;
        course.Title = dto.Title;
        course.Level = dto.Level;
        course.DurationHours = dto.DurationHours;
        _context.Courses.Update(course);
        await _context.SaveChangesAsync();
    }*/

    public async Task DeleteCourse(int id)
    {
        await _context.Courses
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync();
    }
}