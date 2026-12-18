using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;

namespace HealthCare.Application.Services;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public AuthService(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null || !PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
        {
            return null;
        }

        return new LoginResponse
        {
            Token = _jwtService.GenerateToken(user),
            User = new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Title = user.Title
            }
        };
    }

    public List<DemoUserDto> GetDemoUsers()
    {
        return new List<DemoUserDto>
        {
            new() { Role = "Admin", FullName = "Abhishek Agrawal", Email = "abhi@123", Password = "abhi@123", Title = "HR & System Administrator" },
            new() { Role = "FrontDesk", FullName = "Priya Sharma", Email = "frontdesk@healthcare.local", Password = "FrontDesk@123", Title = "Front Desk Coordinator" },
            new() { Role = "Doctor", FullName = "Dr. Rajesh Verma", Email = "doctor@healthcare.local", Password = "Doctor@123", Title = "Chief Medical Officer" },
            new() { Role = "Patient", FullName = "Ananya Gupta", Email = "patient@healthcare.local", Password = "Patient@123", Title = "Registered Patient" }
        };
    }
}
