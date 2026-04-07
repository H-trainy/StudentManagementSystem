using StudentManagementSystem.Dtos;

namespace StudentManagementSystem.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);
        string GenerateJwtToken(string username, string role);
    }
}
