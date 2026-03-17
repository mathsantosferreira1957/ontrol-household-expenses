using ControlHouseholdExpenses.Application.DTOs.Transaction;
using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Enum;
using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Domain.Models;

namespace ControlHouseholdExpenses.Application.UseCases.Transaction
{
    public class GetTransactionTotalsByCategoryUseCase
    {
        private readonly ITransactionRepository _transactionRepository;

        public GetTransactionTotalsByCategoryUseCase(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<TransactionTotalsByCategoryResult> ExecuteAsync(TransactionFilterDto dto)
        {
            var filter = new TransactionFilter
            {
                PageNumber = dto.PageNumber <= 0 ? 1 : dto.PageNumber,
                PageSize = dto.PageSize <= 0 ? 10 : dto.PageSize,
                Id = dto.Id,
                Description = dto.Description,
                MinValue = dto.MinValue,
                MaxValue = dto.MaxValue,
                Type = dto.Type.HasValue ? (TypeTransactionStatus?)dto.Type.Value : null,
                CategoryId = dto.CategoryId,
                PeopleId = dto.PeopleId
            };

            return await _transactionRepository.GetTotalsByCategoryAsync(filter);
        }
    }
}