using ControlHouseholdExpenses.Domain.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlHouseholdExpenses.Domain.Common
{
    public abstract class BaseEntity
    {
        public int Id { get; protected set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public EntityStatus Status { get; set; }

        [NotMapped]
        public string StatusDescription => Status.GetDescription();

        protected BaseEntity()
        {
            CreatedAt = DateTime.UtcNow;
            Status = EntityStatus.Active;
        }

        public void UpdateDate()
        {
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetStatus(EntityStatus status)
        {
            Status = status;
        }
    }
}