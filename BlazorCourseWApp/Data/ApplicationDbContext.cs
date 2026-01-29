using BlazorCourseWApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorCourseWApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):DbContext(options)
{
    public DbSet<Student>  Students { get; set; }
    public DbSet<Course>  Courses { get; set; }
}