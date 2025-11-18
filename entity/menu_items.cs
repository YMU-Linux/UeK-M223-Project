using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Entities
{
    [Table("menu_items")]
    public class MenuItemEntity
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("description")]
        public string? Description { get; set; }

        [Required]
        [Column("price")]
        public decimal Price { get; set; }

        [Required]
        [Column("category")]
        public string Category { get; set; } = string.Empty;

        [Column("available")]
        public bool Available { get; set; }

        // Navigation
        public ICollection<OrderItemEntity>? OrderItems { get; set; }
    }
}
