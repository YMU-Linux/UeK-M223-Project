using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Entities
{
    [Table("orders")]
    public class OrderEntity
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Column("user_id")]
        public long UserId { get; set; }

        [Column("table_id")]
        public long? TableId { get; set; }

        [Required]
        [Column("status")]
        public string Status { get; set; } = string.Empty;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        public UserEntity? User { get; set; }
        public TableEntity? Table { get; set; }

        public ICollection<OrderItemEntity>? OrderItems { get; set; }
    }
}
