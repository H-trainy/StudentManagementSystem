using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Dtos;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

       
        [HttpGet] // Get all students [cite: 5]
        public async Task<IActionResult> GetAll() => Ok(await _studentService.GetAllStudentsAsync());

        [HttpPost] 
        public async Task<IActionResult> Create(StudentDto student)
        {
            await _studentService.AddStudentAsync(student);
            return Ok(new { message = "Student added successfully" });
        }

       
        [HttpPut("{id}")] 
        public async Task<IActionResult> Update(int id, StudentDto student)
        {
            await _studentService.UpdateStudentAsync(id, student);
            return Ok(new { message = "Student updated successfully" });
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Delete(int id)
        {
            await _studentService.DeleteStudentAsync(id);
            return Ok(new { message = "Student deleted successfully" });
        }

    }
}
