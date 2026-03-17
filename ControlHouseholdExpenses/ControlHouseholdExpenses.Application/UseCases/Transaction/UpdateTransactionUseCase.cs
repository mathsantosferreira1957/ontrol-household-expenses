using ControlHouseholdExpenses.Application.DTOs.Transaction;
using ControlHouseholdExpenses.Domain.Enum;
using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Application.UseCases.Transaction
{
    public class UpdateTransactionUseCase
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IPeopleRepository _peopleRepository;
        private readonly ICategoryRepository _categoryRepository;

        public UpdateTransactionUseCase(
            ITransactionRepository transactionRepository,
            IPeopleRepository peopleRepository,
            ICategoryRepository categoryRepository)
        {
            _transactionRepository = transactionRepository;
            _peopleRepository = peopleRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> ExecuteAsync(int id, UpdateTransactionDto dto)
        {
            var transaction = await _transactionRepository.GetEntityByIdAsync(id);

            if (transaction == null)
                return false;

            var people = await _peopleRepository.GetByIdAsync(dto.PeopleId);

            if (people == null)
                throw new ArgumentException("Pessoa não encontrada.");

            if (people.Age < 18 && dto.Type != TypeTransactionStatus.Expense)
                throw new ArgumentException("Para menores de idade, apenas despesas são permitidas.");

            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

            if (category == null)
                throw new ArgumentException("Categoria não encontrada.");

            if ((int)category.Purpose != (int)dto.Type && (int)category.Purpose != 2)
                throw new ArgumentException("A categoria informada não é compatível com o tipo da transação.");

            transaction.Update(
                dto.Description.Trim(),
                dto.Value,
                dto.Type,
                dto.CategoryId,
                dto.PeopleId
            );

            await _transactionRepository.UpdateAsync(transaction);

            return true;
        }
    }
}