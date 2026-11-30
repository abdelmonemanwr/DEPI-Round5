using System.ComponentModel.DataAnnotations;

namespace RepositoryPattern.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Createdby { get; set; }
    }
}
