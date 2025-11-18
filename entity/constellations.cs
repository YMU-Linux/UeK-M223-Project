using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Entities
{
    [Table("constellations")]
    public class ConstellationEntity
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        // Navigation collection
        public ICollection<TableEntity>? Tables { get; set; }
    }
}
