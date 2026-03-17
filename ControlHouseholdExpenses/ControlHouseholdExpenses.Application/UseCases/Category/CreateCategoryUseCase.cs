using ControlHouseholdExpenses.Application.DTOs.Category;
using ControlHouseholdExpenses.Application.DTOs.People;
using ControlHouseholdExpenses.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlHouseholdExpenses.Application.UseCases.Category
{
    public class CreateCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CreateCategoryUseCase(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task ExecuteAsync(CreateCategoryDto dto)
        {
            var category = new Domain.Entities.Category(dto.Description.Trim(), dto.Purpose);

            await _categoryRepository.AddAsync(category);
        }
    }
}
