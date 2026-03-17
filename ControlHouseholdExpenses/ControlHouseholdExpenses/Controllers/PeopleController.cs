using Microsoft.AspNetCore.Mvc;
using ControlHouseholdExpenses.Application.UseCases.People;
using ControlHouseholdExpenses.Application.DTOs.People;
using ControlHouseholdExpenses.Application.UseCases.Transaction;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using ControlHouseholdExpenses.Application.UseCases.Category;


namespace ControlHouseholdExpenses.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class PeopleController : ControllerBase
    {
        private readonly CreatePeopleUseCase _createPeopleUseCase;
        private readonly GetAllPeopleUseCase _getAllPeopleUseCase;
        private readonly GetPeopleByIdUseCase _getPeopleByIdUseCase;
        private readonly DeletePeopleUseCase _deletePeopleUseCase;
        private readonly UpdatePeopleUseCase _updatePeopleUseCase;
        private readonly IValidator<CreatePeopleDto> _createValidator;
        private readonly IValidator<UpdatePeopleDto> _updateValidator;


        public PeopleController(
            CreatePeopleUseCase createPeopleUseCase,
            GetAllPeopleUseCase getAllPeopleUseCase,
            GetPeopleByIdUseCase getPeopleByIdUseCase,
            DeletePeopleUseCase deletePeopleUseCase,
            UpdatePeopleUseCase updatePeopleUseCase,
            IValidator<CreatePeopleDto> createValidator,
            IValidator<UpdatePeopleDto> updateValidator)
        {
            _createPeopleUseCase = createPeopleUseCase;
            _getAllPeopleUseCase = getAllPeopleUseCase;
            _getPeopleByIdUseCase = getPeopleByIdUseCase;
            _deletePeopleUseCase = deletePeopleUseCase;
            _updatePeopleUseCase = updatePeopleUseCase;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePeopleDto dto)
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
                await _createPeopleUseCase.ExecuteAsync(dto);
                return Ok("Pessoa cadastrada com sucesso.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PeopleFilterDto filter)
        {
            var result = await _getAllPeopleUseCase.ExecuteAsync(filter);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _getPeopleByIdUseCase.ExecuteAsync(id);

            if (result == null)
                return NotFound("Pessoa não encontrada.");

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _deletePeopleUseCase.ExecuteAsync(id);

            if (!deleted)
                return NotFound("Pessoa não encontrada.");

            return Ok("Pessoa removida com sucesso.");
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePeopleDto dto)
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
                var updated = await _updatePeopleUseCase.ExecuteAsync(id, dto);

                if (!updated)
                    return NotFound("Pessoa não encontrada.");

                return Ok("Pessoa atualizada com sucesso.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}