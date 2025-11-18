using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Entities
{
    [Table("tables")]
    public class TableEntity
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("capacity")]
        public int Capacity { get; set; }

        [Required]
        [Column("status")]
        public string Status { get; set; } = string.Empty;

        [Column("constellation_id")]
        public long? ConstellationId { get; set; }

        // Navigation Property
        public ConstellationEntity? Constellation { get; set; }
    }
}
