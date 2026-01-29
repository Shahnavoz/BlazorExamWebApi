
using BlazorCourseWApp.Entities;
using BlazorCourseWApp.Entities.Dtos.StudentDtos;

namespace BlazorCourseWApp.Services;

public interface IStudentService
{
    Task<List<Student>> GetStudents();
    Task<Response<Student?>> GetStudent(int id);
    Task<Response<string>> CreateStudent(CreateStudentDto studentDto);
    Task<Response<String>>  UpdateStudent(UpdateStudentDto studentDto);
    Task<Response<String>>  DeleteStudent(int id);
}