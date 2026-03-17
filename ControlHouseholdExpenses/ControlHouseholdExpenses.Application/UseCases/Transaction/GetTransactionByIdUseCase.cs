using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Domain.Models;

namespace ControlHouseholdExpenses.Application.UseCases.Transaction
{
    public class GetTransactionByIdUseCase
    {
        private readonly ITransactionRepository _transactionRepository;

        public GetTransactionByIdUseCase(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<TransactionSummary?> ExecuteAsync(int id)
        {
            return await _transactionRepository.GetByIdAsync(id);
        }
    }
}