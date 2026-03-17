using ControlHouseholdExpenses.Application.DTOs.Category;
using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Application.UseCases.Category
{
    public class GetAllCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetAllCategoryUseCase(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<PagedResult<Domain.Entities.Category>> ExecuteAsync(CategoryFilterDto dto)
        {
            var filter = new CategoryFilter
            {
                PageNumber = dto.PageNumber <= 0 ? 1 : dto.PageNumber,
                PageSize = dto.PageSize <= 0 ? 10 : dto.PageSize,
                Id = dto.Id,
                Description = dto.Description,
                Purpose = dto.Purpose
            };

            return await _categoryRepository.GetAllAsync(filter);
        }
    }
}