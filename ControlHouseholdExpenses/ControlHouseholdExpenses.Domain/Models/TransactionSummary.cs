using ControlHouseholdExpenses.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlHouseholdExpenses.Domain.Models
{
    public class TransactionSummary
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public TypeTransactionStatus Type { get; set; }
        public string TypeDescription { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int PeopleId { get; set; }
        public string PeopleName { get; set; } = string.Empty;
    }
}
