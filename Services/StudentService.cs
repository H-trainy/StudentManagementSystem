using StudentManagementSystem.Dtos;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;

namespace StudentManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository repository, ILogger<StudentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            _logger.LogInformation("Fetching all students");
            return await _repository.GetAllAsync();
        }

        public async Task AddStudentAsync(StudentDto studentDto)
        {
            _logger.LogInformation("Adding new student: {Name}", studentDto.Name);
            
            var student = new Student
            {
                Name = studentDto.Name,
                Email = studentDto.Email,
                Age = studentDto.Age,
                Course = studentDto.Course,
                CreatedDate = DateTime.UtcNow
            };

            await _repository.AddAsync(student);
            _logger.LogInformation("Student added successfully with ID: {Id}", student.Id);
        }

        public async Task UpdateStudentAsync(int id, StudentDto studentDto)
        {
            _logger.LogInformation("Updating student with ID: {Id}", id);
            
            var student = await _repository.GetByIdAsync(id);
            if (student == null)
            {
                _logger.LogWarning("Student with ID: {Id} not found", id);
                throw new KeyNotFoundException($"Student with ID {id} not found");
            }

            student.Name = studentDto.Name;
            student.Email = studentDto.Email;
            student.Age = studentDto.Age;
            student.Course = studentDto.Course;

            await _repository.UpdateAsync(student);
            _logger.LogInformation("Student with ID: {Id} updated successfully", id);
        }

        public async Task DeleteStudentAsync(int id)
        {
            _logger.LogInformation("Deleting student with ID: {Id}", id);
            
            if (!await _repository.ExistsAsync(id))
            {
                _logger.LogWarning("Student with ID: {Id} not found", id);
                throw new KeyNotFoundException($"Student with ID {id} not found");
            }

            await _repository.DeleteAsync(id);
            _logger.LogInformation("Student with ID: {Id} deleted successfully", id);
        }
    }
}
