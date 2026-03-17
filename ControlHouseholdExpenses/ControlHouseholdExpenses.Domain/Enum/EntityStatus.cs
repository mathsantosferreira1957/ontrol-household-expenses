using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlHouseholdExpenses.Domain.Enum
{
    public enum EntityStatus
    {
        [Description("Ativo")]
        Active = 0,

        [Description("Inativo")]
        Inactive = 1,

        [Description("Pendente")]
        Pendente = 2,
    }
}