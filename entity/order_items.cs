using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Entities
{
    [Table("order_items")]
    public class OrderItemEntity
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Column("order_id")]
        public long OrderId { get; set; }

        [Column("menu_item_id")]
        public long MenuItemId { get; set; }

        [Required]
        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("special_instructions")]
        public string? SpecialInstructions { get; set; }

        [Required]
        [Column("status")]
        public string Status { get; set; } = string.Empty;

        public OrderEntity? Order { get; set; }
        public MenuItemEntity? MenuItem { get; set; }
    }
}
