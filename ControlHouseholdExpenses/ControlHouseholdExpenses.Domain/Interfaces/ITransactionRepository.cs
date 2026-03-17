using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Models;

namespace ControlHouseholdExpenses.Domain.Interfaces
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction transaction);
        Task<PagedResult<TransactionSummary>> GetAllAsync(TransactionFilter filter);
        Task<TransactionTotalsSummary> GetTotalsAsync(TransactionFilter filter);
        Task<TransactionTotalsByPeopleResult> GetTotalsByPeopleAsync(TransactionFilter filter);
        Task<TransactionTotalsByCategoryResult> GetTotalsByCategoryAsync(TransactionFilter filter);
        Task<List<TransactionSummary>> GetLastHourTransactionsAsync();
        Task<TransactionSummary?> GetByIdAsync(int id);
        Task<Transaction?> GetEntityByIdAsync(int id);
        Task UpdateAsync(Transaction transaction);
        Task DeleteAsync(Transaction transaction);
    }
}