using System;
using MISA.AMIS.SX.Core.Common;

namespace MISA.AMIS.SX.Core.Entities
{
    public abstract class BaseEntity
    {
        [Column("id", Sortable = true)] 
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Column("created_at", Sortable = true)] 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [Column("updated_at", Sortable = true)] 
        public DateTime? UpdatedAt { get; set; }
    }
}
