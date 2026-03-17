using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Domain.Models;

namespace ControlHouseholdExpenses.Application.UseCases.Transaction
{
    public class GetLastHourTransactionsUseCase
    {
        private readonly ITransactionRepository _repository;

        public GetLastHourTransactionsUseCase(ITransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TransactionSummary>> ExecuteAsync()
        {
            return await _repository.GetLastHourTransactionsAsync();
        }
    }
}