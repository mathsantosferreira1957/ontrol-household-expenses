using ControlHouseholdExpenses.Domain.Entities;

namespace ControlHouseholdExpenses.Domain.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}