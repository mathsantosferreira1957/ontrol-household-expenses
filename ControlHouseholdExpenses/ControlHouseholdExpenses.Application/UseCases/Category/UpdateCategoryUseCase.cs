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
    public class UpdateCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository;


        public UpdateCategoryUseCase(
            ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> ExecuteAsync(int id, UpdateCategoryDto dto)
        {

            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
                throw new ArgumentException("Categoria não encontrada.");

            category.Update(
                dto.Description.Trim(),
                dto.Purpose
            );

            await _categoryRepository.UpdateAsync(category);

            return true;
        }
    }
}
