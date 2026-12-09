using Microsoft.AspNetCore.Identity;
using TaskManagement.DTOs;
using TaskManagement.Interfaces;
using TaskManagement.Models;

namespace TaskManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly DataStore _store;
        private readonly IPasswordHasher<User> _passwordHasher;
        public AuthService(
            DataStore store,
            IPasswordHasher<User> passwordHasher,
            JwtService jwtService)
        {
            _store = store;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }
        private readonly JwtService _jwtService;
        public string Register(RegisterDto dto)
        {
            var existingUser = _store.Users.FirstOrDefault(
             u => u.Email.Equals(
                 dto.Email,
                 StringComparison.OrdinalIgnoreCase));

            if (existingUser != null)
            {
                return "Email already registered";
            }
            var user = new User
            {
                Id = _store.Users.Count + 1,
                Name = dto.Name,
                Email = dto.Email,
                Role = "User"
            };

            // Hash password
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                dto.Password);

            // Store user
            _store.Users.Add(user);

            return "Registration successful";
        }

        public LoginResponseDto Login(LoginDto dto)
        {
            var user = _store.Users.FirstOrDefault(
                u => u.Email.Equals(
                    dto.Email,
                    StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            var token = _jwtService.GenerateToken(user);

            return new LoginResponseDto
            {
                Message = "Login successful",
                Token = token
            };
        }

    }
}