using Microsoft.EntityFrameworkCore;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Infrastructure.Data;
using ControlHouseholdExpenses.Domain.Common;

namespace ControlHouseholdExpenses.Infrastructure.Repositories
{
    public class PeopleRepository : IPeopleRepository
    {
        private readonly AppDbContext _context;

        public PeopleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(People people)
        {
            await _context.People.AddAsync(people);
            await _context.SaveChangesAsync();
        }

        public async Task<PagedResult<People>> GetAllAsync(PeopleFilter filter)
        {
            var query = _context.People
                .AsNoTracking()
                .AsQueryable();

            // Filtro por id
            if (filter.id.HasValue)
                query = query.Where(p => p.Id == filter.id.Value);

            // Filtro por idade
            if (filter.Age.HasValue)
                query = query.Where(p => p.Age == filter.Age.Value);

            // Filtro por status
            if (filter.Status.HasValue)
                query = query.Where(p => p.Status == filter.Status.Value);

            // Filtro por nome
            if (!string.IsNullOrWhiteSpace(filter.Name))
                query = query.Where(p => p.Name.Contains(filter.Name));

            var totalRecords = await query.CountAsync();

            var items = await query
                .OrderBy(p => p.Id)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PagedResult<People>
            {
                Items = items,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalRecords = totalRecords
            };
        }

        public async Task<People?> GetByIdAsync(int id)
        {
            return await _context.People.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(People people)
        {
            _context.People.Update(people);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(People people)
        {
            _context.People.Remove(people);
            await _context.SaveChangesAsync();
        }
    }
}