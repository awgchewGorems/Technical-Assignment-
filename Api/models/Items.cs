
using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class Items
    {
        [Key]
        public int Id { get; set; }
        public Guid? Ids { get; set; }
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(255)]
        public string? Content { get; set; }
        public string? Username { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
    }
}
