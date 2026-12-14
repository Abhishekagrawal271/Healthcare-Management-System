using HealthCare.Domain.Entities;

namespace HealthCare.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
