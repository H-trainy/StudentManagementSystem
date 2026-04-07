using StudentManagementSystem.Dtos;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services
{
    // IStudentService.cs
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync(); // Get all [cite: 5]
        Task AddStudentAsync(StudentDto studentDto); // Add [cite: 6]
        Task UpdateStudentAsync(int id, StudentDto studentDto); // Update [cite: 7]
        Task DeleteStudentAsync(int id); // Delete [cite: 8] }
    }
}
