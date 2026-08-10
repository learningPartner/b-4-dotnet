using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace b34test.Model
{
    [Table("productTbl_chetan")]
    public class ProductMasteModel
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int prodId { get; set; }
        [Required]
        public int catId { get; set; }
        [Required]
        [MaxLength(50)]
        public string prodName { get; set; } = string.Empty;
        [MaxLength(10)]
        public string prodPrice { get; set; } = string.Empty;
        [MaxLength(20)]
        public string prodImage { get; set; } = string.Empty;
        [MaxLength(1000)]
        public string prodDesc { get; set; } = string.Empty; 

    }
}
