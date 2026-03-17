using Microsoft.EntityFrameworkCore;
using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Domain.Models;
using ControlHouseholdExpenses.Infrastructure.Data;
using ControlHouseholdExpenses.Domain.Enum;

namespace ControlHouseholdExpenses.Infrastructure.Repositories
{
    /// <summary>
    /// Repositório responsável pela persistência de transações.
    /// Implementa operações de leitura e escrita utilizando Entity Framework.
    /// </summary>
    /// <remarks>
    /// Inclui consultas paginadas e filtros dinâmicos para evitar retorno
    /// excessivo de dados e melhorar a performance da API.
    /// </remarks>
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;

        public TransactionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Retorna uma lista paginada de transações com filtros opcionais.
        /// </summary>
        /// <remarks>
        /// Os filtros são aplicados dinamicamente conforme os parâmetros enviados.
        /// A paginação é feita com Skip e Take para reduzir o volume de dados retornado.
        /// </remarks>
        public async Task<PagedResult<TransactionSummary>> GetAllAsync(TransactionFilter filter)
        {
            var query = ApplyFilters(filter);

            var totalRecords = await query.CountAsync();

            var items = await query
                .OrderBy(t => t.Id)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(t => new TransactionSummary
                {
                    Id = t.Id,
                    Description = t.Description,
                    Value = t.Value,
                    Type = t.Type,
                    TypeDescription = t.TypeDescription,
                    CategoryId = t.CategoryId,
                    CategoryName = t.Category.Description,
                    PeopleId = t.PeopleId,
                    PeopleName = t.People.Name
                })
                .ToListAsync();

            return new PagedResult<TransactionSummary>
            {
                Items = items,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalRecords = totalRecords
            };
        }

        /// <summary>
        /// Retorna o resumo financeiro das transações com base nos filtros informados.
        /// </summary>
        /// <remarks>
        /// Este método calcula:
        /// - total de despesas
        /// - total de receitas
        /// - saldo final
        ///
        /// No SQLite, o operador Sum sobre decimal não é suportado diretamente.
        /// Por isso, os valores são carregados em memória e a soma é feita na aplicação.
        /// </remarks>
        public async Task<TransactionTotalsSummary> GetTotalsAsync(TransactionFilter filter)
        {
            var query = ApplyFilters(filter);

            // Busca apenas os campos necessários para o cálculo
            var transactions = await query
                .Select(t => new
                {
                    t.Type,
                    t.Value
                })
                .ToListAsync();

            // Soma em memória para evitar limitação do SQLite com decimal
            var totalExpenses = transactions
                .Where(t => t.Type == Domain.Enum.TypeTransactionStatus.Expense)
                .Sum(t => t.Value);

            var totalIncomes = transactions
                .Where(t => t.Type == Domain.Enum.TypeTransactionStatus.Income)
                .Sum(t => t.Value);

            var balance = totalIncomes - totalExpenses;

            return new TransactionTotalsSummary
            {
                TotalExpenses = totalExpenses,
                TotalIncomes = totalIncomes,
                Balance = balance
            };
        }

        private IQueryable<Transaction> ApplyFilters(TransactionFilter filter)
        {
            // Consulta base sem rastreamento para melhorar performance em leitura
            var query = _context.Transactions
                .AsNoTracking()
                .AsQueryable();

            // Filtro por Id
            if (filter.Id.HasValue)
                query = query.Where(t => t.Id == filter.Id.Value);
            // Filtro por descrição
            if (!string.IsNullOrWhiteSpace(filter.Description))
                query = query.Where(t => t.Description.Contains(filter.Description));
            // Filtro por valor mínimo
            if (filter.MinValue.HasValue)
                query = query.Where(t => t.Value >= filter.MinValue.Value);
            // Filtro por valor máximo
            if (filter.MaxValue.HasValue)
                query = query.Where(t => t.Value <= filter.MaxValue.Value);
            // Filtro por tipo
            if (filter.Type.HasValue)
                query = query.Where(t => t.Type == filter.Type.Value);
            // Filtro por categoria
            if (filter.CategoryId.HasValue)
                query = query.Where(t => t.CategoryId == filter.CategoryId.Value);
            // Filtro por pessoa
            if (filter.PeopleId.HasValue)
                query = query.Where(t => t.PeopleId == filter.PeopleId.Value);

            return query;
        }

        /// <summary>
        /// Retorna os totais agrupados por pessoa, respeitando os filtros informados.
        /// </summary>
        public async Task<TransactionTotalsByPeopleResult> GetTotalsByPeopleAsync(TransactionFilter filter)
        {
            var query = ApplyFilters(filter);

            var transactions = await query
                .Select(t => new
                {
                    t.PeopleId,
                    PeopleName = t.People.Name,
                    t.Type,
                    t.Value
                })
                .ToListAsync();

            var items = transactions
                .GroupBy(t => new { t.PeopleId, t.PeopleName })
                .Select(group => new TransactionTotalsItemByPeople
                {
                    PeopleId = group.Key.PeopleId,
                    PeopleName = group.Key.PeopleName,
                    TotalExpenses = group
                        .Where(x => x.Type == TypeTransactionStatus.Expense)
                        .Sum(x => x.Value),
                    TotalIncomes = group
                        .Where(x => x.Type == TypeTransactionStatus.Income)
                        .Sum(x => x.Value),
                    Balance = group
                        .Where(x => x.Type == TypeTransactionStatus.Income)
                        .Sum(x => x.Value)
                        -
                        group.Where(x => x.Type == TypeTransactionStatus.Expense)
                        .Sum(x => x.Value)
                })
                .OrderBy(x => x.PeopleName)
                .ToList();

            var total = new TransactionTotalsSummary
            {
                TotalExpenses = items.Sum(x => x.TotalExpenses),
                TotalIncomes = items.Sum(x => x.TotalIncomes),
                Balance = items.Sum(x => x.Balance)
            };

            return new TransactionTotalsByPeopleResult
            {
                Items = items,
                Total = total
            };
        }

        /// <summary>
        /// Retorna os totais agrupados por categoria, respeitando os filtros informados.
        /// </summary>
        public async Task<TransactionTotalsByCategoryResult> GetTotalsByCategoryAsync(TransactionFilter filter)
        {
            var query = ApplyFilters(filter);

            var transactions = await query
                .Select(t => new
                {
                    t.CategoryId,
                    CategoryDescription = t.Category.Description,
                    t.Type,
                    t.Value
                })
                .ToListAsync();

            var items = transactions
                .GroupBy(t => new { t.CategoryId, t.CategoryDescription })
                .Select(group => new TransactionTotalsItemByCategory
                {
                    CategoryId = group.Key.CategoryId,
                    CategoryDescription = group.Key.CategoryDescription,
                    TotalExpenses = group
                        .Where(x => x.Type == TypeTransactionStatus.Expense)
                        .Sum(x => x.Value),
                    TotalIncomes = group
                        .Where(x => x.Type == TypeTransactionStatus.Income)
                        .Sum(x => x.Value),
                    Balance = group
                        .Where(x => x.Type == TypeTransactionStatus.Income)
                        .Sum(x => x.Value)
                        -
                        group.Where(x => x.Type == TypeTransactionStatus.Expense)
                        .Sum(x => x.Value)
                })
                .OrderBy(x => x.CategoryDescription)
                .ToList();

            var total = new TransactionTotalsSummary
            {
                TotalExpenses = items.Sum(x => x.TotalExpenses),
                TotalIncomes = items.Sum(x => x.TotalIncomes),
                Balance = items.Sum(x => x.Balance)
            };

            return new TransactionTotalsByCategoryResult
            {
                Items = items,
                Total = total
            };
        }


        /// <summary>
        /// Retorna todas as transações realizadas na última hora.
        /// </summary>
        /// <remarks>
        /// Utiliza a data de criação da transação (CreatedAt) como referência.
        /// O filtro considera o horário atual (UTC) menos 1 hora.
        /// </remarks>
        public async Task<List<TransactionSummary>> GetLastHourTransactionsAsync()
        {
            var oneHourAgo = DateTime.UtcNow.AddHours(-1);

            return await _context.Transactions
                .AsNoTracking()
                .Where(t => t.CreatedAt >= oneHourAgo)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TransactionSummary
                {
                    Id = t.Id,
                    Description = t.Description,
                    Value = t.Value,
                    Type = t.Type,
                    TypeDescription = t.TypeDescription,

                    CategoryId = t.CategoryId,
                    CategoryName = t.Category.Description,

                    PeopleId = t.PeopleId,
                    PeopleName = t.People.Name
                })
                .ToListAsync();
        }

        public async Task<TransactionSummary?> GetByIdAsync(int id)
        {
            return await _context.Transactions
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TransactionSummary
                {
                    Id = t.Id,
                    Description = t.Description,
                    Value = t.Value,
                    Type = t.Type,
                    TypeDescription = t.TypeDescription,

                    CategoryId = t.CategoryId,
                    CategoryName = t.Category.Description,

                    PeopleId = t.PeopleId,
                    PeopleName = t.People.Name
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Transaction?> GetEntityByIdAsync(int id)
        {
            return await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task UpdateAsync(Transaction transaction)
        {
            _context.Transactions.Update(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Transaction transaction)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
        }
    }
}