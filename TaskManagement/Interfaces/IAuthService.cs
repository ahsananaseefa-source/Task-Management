using TaskManagement.DTOs;

namespace TaskManagement.Interfaces
{
    public interface IAuthService
    {
        string Register(RegisterDto dto);
        LoginResponseDto Login(LoginDto dto);
    }
}