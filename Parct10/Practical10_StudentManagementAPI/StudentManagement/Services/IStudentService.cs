using StudentManagement.DTOs;
using StudentManagement.Models;

namespace StudentManagement.Services;

public interface IStudentService
{
    Task<List<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<Student> CreateAsync(StudentDto dto);
    Task<Student?> UpdateAsync(int id, StudentDto dto);
    Task<bool> DeleteAsync(int id);
}
