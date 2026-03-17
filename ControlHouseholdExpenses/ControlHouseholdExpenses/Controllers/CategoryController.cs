using Microsoft.AspNetCore.Mvc;
using ControlHouseholdExpenses.Application.UseCases.Category;
using ControlHouseholdExpenses.Application.DTOs.Category;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using ControlHouseholdExpenses.Application.DTOs.People;
using ControlHouseholdExpenses.Application.UseCases.People;

namespace ControlHouseholdExpenses.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly CreateCategoryUseCase _createCategoryUseCase;
        private readonly GetAllCategoryUseCase _getAllCategoryUseCase;
        private readonly GetCategoryByIdUseCase _getCategoryByIdUseCase;
        private readonly UpdateCategoryUseCase _updateCategoryUseCase;
        private readonly IValidator<CreateCategoryDto> _createValidator;
        private readonly IValidator<UpdateCategoryDto> _updateValidator;



        public CategoryController(
            CreateCategoryUseCase createCategoryUseCase,
            GetAllCategoryUseCase getAllCategoryUseCase,
            GetCategoryByIdUseCase getCategoryByIdUseCase,
            UpdateCategoryUseCase updateCategoryUseCase,
            IValidator<CreateCategoryDto> createValidator,
            IValidator<UpdateCategoryDto> updateValidator)
        {
            _createCategoryUseCase = createCategoryUseCase;
            _getAllCategoryUseCase = getAllCategoryUseCase;
            _getCategoryByIdUseCase = getCategoryByIdUseCase;
            _updateCategoryUseCase = updateCategoryUseCase;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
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
                await _createCategoryUseCase.ExecuteAsync(dto);
                return Ok("Categoria cadastrada com sucesso.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] CategoryFilterDto filter)
        {
            var result = await _getAllCategoryUseCase.ExecuteAsync(filter);
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _getCategoryByIdUseCase.ExecuteAsync(id);

            if (result == null)
                return NotFound("Categoria não encontrada.");

            return Ok(result);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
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
                var updated = await _updateCategoryUseCase.ExecuteAsync(id, dto);

                if (!updated)
                    return NotFound("Categoria não encontrada.");

                return Ok("Categoria atualizada com sucesso.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}