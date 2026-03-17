using Microsoft.EntityFrameworkCore;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Infrastructure.Data;
using ControlHouseholdExpenses.Domain.Common;

namespace ControlHouseholdExpenses.Infrastructure.Repositories
{
    /// <summary>
    /// Repositório responsável por gerenciar categorias no banco de dados.
    /// </summary>
    /// <remarks>
    /// As consultas utilizam paginação para melhorar a performance da API.
    /// </remarks>
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task<PagedResult<Category>> GetAllAsync(CategoryFilter filter)
        {
            var query = _context.Categories
                .AsNoTracking()
                .AsQueryable();

            // Filtro por ID
            if (filter.Id.HasValue)
                query = query.Where(c => c.Id == filter.Id.Value);

            // Filtro por descrição
            if (!string.IsNullOrWhiteSpace(filter.Description))
                query = query.Where(c => c.Description.Contains(filter.Description));

            // Filtro por finalidade (enum)
            if (filter.Purpose.HasValue)
                query = query.Where(c => c.Purpose == filter.Purpose.Value);

            var totalRecords = await query.CountAsync();

            var items = await query
                .OrderBy(c => c.Id)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PagedResult<Category>
            {
                Items = items,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalRecords = totalRecords
            };
        }
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }
    }
}
