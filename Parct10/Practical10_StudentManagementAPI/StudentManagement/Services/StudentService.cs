using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.DTOs;
using StudentManagement.Models;

namespace StudentManagement.Services;

public class StudentService : IStudentService
{
    private readonly AppDbContext _db;
    public StudentService(AppDbContext db) => _db = db;

    public async Task<List<Student>> GetAllAsync() =>
        await _db.Students.AsNoTracking().ToListAsync();

    public async Task<Student?> GetByIdAsync(int id) =>
        await _db.Students.FindAsync(id);

    public async Task<Student> CreateAsync(StudentDto dto)
    {
        var student = new Student
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Course = dto.Course,
            DateOfBirth = dto.DateOfBirth
        };
        _db.Students.Add(student);
        await _db.SaveChangesAsync();
        return student;
    }

    public async Task<Student?> UpdateAsync(int id, StudentDto dto)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null) return null;

        student.FirstName = dto.FirstName;
        student.LastName = dto.LastName;
        student.Email = dto.Email;
        student.Course = dto.Course;
        student.DateOfBirth = dto.DateOfBirth;

        await _db.SaveChangesAsync();
        return student;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is null) return false;

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
        return true;
    }
}
