using HealthCare.Domain.Entities;

namespace HealthCare.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
}
