using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace b34test.Model
{
    [Table("category_chetan")]
    public class Category
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int categoryId { get; set; }
        [MaxLength(50)]
        public string categoryName { get; set; } = string.Empty;
        public string? logo  { get; set; } = string.Empty;
    }
}
