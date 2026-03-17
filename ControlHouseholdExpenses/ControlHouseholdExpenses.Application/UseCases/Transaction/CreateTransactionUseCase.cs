using ControlHouseholdExpenses.Application.DTOs.Transaction;
using ControlHouseholdExpenses.Domain.Enum;
using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Application.UseCases.Transaction
{
    /// <summary>
    /// Caso de uso responsável por criar uma nova transação.
    /// Aplica validações de negócio antes de persistir os dados.
    /// </summary>
    /// <remarks>
    /// Regra importante:
    /// Pessoas menores de 18 anos só podem registrar despesas.
    /// </remarks>
    public class CreateTransactionUseCase
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IPeopleRepository _peopleRepository;
        private readonly ICategoryRepository _categoryRepository;

        public CreateTransactionUseCase(
            ITransactionRepository transactionRepository,
            IPeopleRepository peopleRepository,
            ICategoryRepository categoryRepository)
        {
            _transactionRepository = transactionRepository;
            _peopleRepository = peopleRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task ExecuteAsync(CreateTransactionDto dto)
        {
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

            var transaction = new Domain.Entities.Transaction(
                dto.Description.Trim(),
                dto.Value,
                dto.Type,
                dto.CategoryId,
                dto.PeopleId
            );

            await _transactionRepository.AddAsync(transaction);
        }
    }
}