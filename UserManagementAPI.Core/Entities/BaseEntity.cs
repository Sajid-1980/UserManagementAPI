using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Core.Entities
{
    public abstract class BaseEntity
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public DateTime? DateUpdated { get; set; }
        public string? CreatedBy { get; set; } = "System";
        public string? UpdatedBy { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DateDeleted { get; set; }
        public string? DeletedBy { get; set; }
    }
}
