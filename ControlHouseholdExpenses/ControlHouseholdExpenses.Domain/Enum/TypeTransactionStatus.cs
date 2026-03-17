using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlHouseholdExpenses.Domain.Enum
{
    public enum TypeTransactionStatus
    {
        [Description("Despesa")]
        Expense = 0,

        [Description("Receita")]
        Income = 1
    }
}
