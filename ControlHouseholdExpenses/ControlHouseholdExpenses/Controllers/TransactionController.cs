using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using ControlHouseholdExpenses.Application.DTOs.Transaction;
using ControlHouseholdExpenses.Application.UseCases.Transaction;
using Microsoft.AspNetCore.Authorization;

namespace ControlHouseholdExpenses.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly CreateTransactionUseCase _createTransactionUseCase;
        private readonly GetLastHourTransactionsUseCase _getLastHourTransactionsUseCase;
        private readonly GetTransactionTotalsUseCase _getTransactionTotalsUseCase;
        private readonly GetTransactionTotalsByPeopleUseCase _getTransactionTotalsByPeopleUseCase;
        private readonly GetTransactionTotalsByCategoryUseCase _getTransactionTotalsByCategoryUseCase;
        private readonly GetAllTransactionsUseCase _getAllTransactionsUseCase;
        private readonly GetTransactionByIdUseCase _getTransactionByIdUseCase;
        private readonly UpdateTransactionUseCase _updateTransactionUseCase;
        private readonly DeleteTransactionUseCase _deleteTransactionUseCase;
        private readonly IValidator<CreateTransactionDto> _createValidator;
        private readonly IValidator<UpdateTransactionDto> _updateValidator;

        public TransactionController(
            CreateTransactionUseCase createTransactionUseCase,
            GetAllTransactionsUseCase getAllTransactionsUseCase,
            GetTransactionByIdUseCase getTransactionByIdUseCase,
            UpdateTransactionUseCase updateTransactionUseCase,
            DeleteTransactionUseCase deleteTransactionUseCase,
            IValidator<CreateTransactionDto> createValidator,
            IValidator<UpdateTransactionDto> updateValidator,
            GetTransactionTotalsUseCase getTransactionTotalsUseCase,
            GetLastHourTransactionsUseCase getLastHourTransactionsUseCase,
            GetTransactionTotalsByPeopleUseCase getTransactionTotalsByPeopleUseCase,
            GetTransactionTotalsByCategoryUseCase getTransactionTotalsByCategoryUseCase)
        {
            _createTransactionUseCase = createTransactionUseCase;
            _getAllTransactionsUseCase = getAllTransactionsUseCase;
            _getTransactionByIdUseCase = getTransactionByIdUseCase;
            _updateTransactionUseCase = updateTransactionUseCase;
            _deleteTransactionUseCase = deleteTransactionUseCase;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _getTransactionTotalsUseCase = getTransactionTotalsUseCase;
            _getLastHourTransactionsUseCase = getLastHourTransactionsUseCase;
            _getTransactionTotalsByPeopleUseCase = getTransactionTotalsByPeopleUseCase;
            _getTransactionTotalsByCategoryUseCase = getTransactionTotalsByCategoryUseCase;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionDto dto)
        {
            var validationResult = await _createValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(x => x.ErrorMessage)
                    .ToList();

                return BadRequest(errors);
            }

            try
            {
                await _createTransactionUseCase.ExecuteAsync(dto);
                return Ok("Transação cadastrada com sucesso.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] TransactionFilterDto filter)
        {
            var result = await _getAllTransactionsUseCase.ExecuteAsync(filter);
            return Ok(result);
        }

        [HttpGet("totals")]
        public async Task<IActionResult> GetTotals([FromQuery] TransactionFilterDto filter)
        {
            var result = await _getTransactionTotalsUseCase.ExecuteAsync(filter);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _getTransactionByIdUseCase.ExecuteAsync(id);

            if (result == null)
                return NotFound("Transação não encontrada.");

            return Ok(result);
        }

        [HttpGet("last-hour")]
        public async Task<IActionResult> GetLastHour()
        {
            var result = await _getLastHourTransactionsUseCase.ExecuteAsync();
            return Ok(result);
        }

        [HttpGet("totals-by-people")]
        public async Task<IActionResult> GetTotalsByPeople([FromQuery] TransactionFilterDto filter)
        {
            var result = await _getTransactionTotalsByPeopleUseCase.ExecuteAsync(filter);
            return Ok(result);
        }

        [HttpGet("totals-by-category")]
        public async Task<IActionResult> GetTotalsByCategory([FromQuery] TransactionFilterDto filter)
        {
            var result = await _getTransactionTotalsByCategoryUseCase.ExecuteAsync(filter);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTransactionDto dto)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(x => x.ErrorMessage)
                    .ToList();

                return BadRequest(errors);
            }

            try
            {
                var updated = await _updateTransactionUseCase.ExecuteAsync(id, dto);

                if (!updated)
                    return NotFound("Transação não encontrada.");

                return Ok("Transação atualizada com sucesso.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _deleteTransactionUseCase.ExecuteAsync(id);

            if (!deleted)
                return NotFound("Transação não encontrada.");

            return Ok("Transação removida com sucesso.");
        }
    }
}