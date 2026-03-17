using ControlHouseholdExpenses.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlHouseholdExpenses.Application.UseCases.Category
{
    public class GetCategoryByIdUseCase
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryByIdUseCase(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Domain.Entities.Category?> ExecuteAsync(int id)
        {
            return await _categoryRepository.GetByIdAsync(id);
        }
    }
}
