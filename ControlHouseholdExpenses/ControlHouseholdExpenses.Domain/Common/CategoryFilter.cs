using ControlHouseholdExpenses.Domain.Enum;

namespace ControlHouseholdExpenses.Domain.Common
{
    /// <summary>
    /// Representa os filtros utilizados na consulta paginada de categorias.
    /// </summary>
    public class CategoryFilter
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? Id { get; set; }
        public string? Description { get; set; }
        public PurposeStatus? Purpose { get; set; }
    }
}