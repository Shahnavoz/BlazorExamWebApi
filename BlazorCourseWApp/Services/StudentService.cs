using System.Net;
using BlazorCourseWApp.Data;
using BlazorCourseWApp.Entities;
using BlazorCourseWApp.Entities.Dtos.StudentDtos;
using Microsoft.EntityFrameworkCore;

namespace BlazorCourseWApp.Services;

public class StudentService(ApplicationDbContext context) : IStudentService
{
    public async Task<List<Student>> GetStudents()
    {
        var student = context.Students.ToListAsync();
        return await student;
    }

    public async Task<Response<Student?>> GetStudent(int id)
    {
        var student = await context.Students.FindAsync(id);
        return student == null
            ? new Response<Student?>(HttpStatusCode.InternalServerError, "Server Error!")
            : new Response<Student?>(HttpStatusCode.OK, "Success");
    }

    public async Task<Response<string>> CreateStudent(CreateStudentDto dto)
    {
        if (dto == null) return new Response<string>(HttpStatusCode.BadRequest, "Данные студента не переданы");

        if (string.IsNullOrWhiteSpace(dto.FullName))
            return new Response<string>(HttpStatusCode.BadRequest, "Имя и фамилия обязательны");

        try
        {
            var student = new Student
            {
                FullName = dto.FullName.Trim(),
                Email = dto.Email?.Trim(),
                CourseId = dto.CourseId
            };

            await context.Students.AddAsync(student);

            var row = await context.SaveChangesAsync();

            if (row == 0)
                return new Response<string>(HttpStatusCode.InternalServerError, "Не удалось сохранить студента");

            var result = student.Id.ToString();

            return new Response<string>(HttpStatusCode.OK, "Студент успешно создан", result);
        }
        catch (DbUpdateException dbEx)
        {
            return new Response<string>(
                HttpStatusCode.Conflict,
                "Студент с таким email уже существует или нарушены связи");
        }
        catch (Exception ex)
        {
            return new Response<string>(
                HttpStatusCode.InternalServerError,
                "Ошибка сервера при создании студента");
        }
    }

   public async Task<Response<string>> UpdateStudent(UpdateStudentDto dto)
{
    if (dto == null)
    {
        return new Response<string>(HttpStatusCode.BadRequest, "Некорректные данные студента");
    }

    try
    {
        var student = await context.Students
            .FirstOrDefaultAsync(s => s.Id == dto.Id);

        if (student == null)
        {
            return new Response<string>(HttpStatusCode.NotFound, "Студент не найден");
        }
        if (!string.IsNullOrWhiteSpace(dto.FullName))
            student.FullName = dto.FullName.Trim();
        int affectedRows = await context.SaveChangesAsync();

        if (affectedRows == 0)
        {
            return new Response<string>(HttpStatusCode.OK, "Изменений не было (данные совпадают)");
        }

        return new Response<string>(HttpStatusCode.OK, "Студент успешно обновлён");
    }
    catch (DbUpdateConcurrencyException)
    {
        return new Response<string>(HttpStatusCode.Conflict, "Конфликт версий данных — студент был изменён другим пользователем");
    }
    catch (DbUpdateException dbEx)
    {
        string message = "Не удалось сохранить изменения. Возможно, email уже занят или нарушены связи.";
        return new Response<string>(HttpStatusCode.Conflict, message);
    }
    catch (Exception ex)
    {
        return new Response<string>(HttpStatusCode.InternalServerError, "Ошибка сервера при обновлении студента");
    }
}

    public async Task<Response<string>> DeleteStudent(int id)
    {
        var student = await context.Students.FindAsync(id);
        context.Students.Remove(student);
        var row = await context.SaveChangesAsync();
        return row == 0
            ? new Response<string>(HttpStatusCode.InternalServerError, "Server Error!")
            : new Response<string>(HttpStatusCode.OK, "Success");
    }

    
}