using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Entities;

namespace ControlHouseholdExpenses.Domain.Interfaces
{
    public interface ICategoryRepository
    {
        Task AddAsync(Category category);
        Task<PagedResult<Category>> GetAllAsync(CategoryFilter filter);
        Task<Category?> GetByIdAsync(int id);
        Task UpdateAsync(Category category);
    }
}