using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Entities;

namespace ControlHouseholdExpenses.Domain.Interfaces
{
    public interface IPeopleRepository
    {
        Task AddAsync(People people);
        Task<PagedResult<People>> GetAllAsync(PeopleFilter filter);
        Task<People?> GetByIdAsync(int id);
        Task UpdateAsync(People people);
        Task DeleteAsync(People people);
    }
}