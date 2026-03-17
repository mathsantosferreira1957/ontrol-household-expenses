using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Application.UseCases.Transaction
{
    public class DeleteTransactionUseCase
    {
        private readonly ITransactionRepository _transactionRepository;

        public DeleteTransactionUseCase(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            var transaction = await _transactionRepository.GetEntityByIdAsync(id);

            if (transaction == null)
                return false;

            await _transactionRepository.DeleteAsync(transaction);

            return true;
        }
    }
}