using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;

namespace b34test.Model
{
    [Table("ecom_product_chetan")]
    public class EComProductDetails
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int prodId { get; set; }
        public string prodName { get; set; } = string.Empty;
        public string shortName { get; set; } = string.Empty;
        public string mainImage { get; set; } = string.Empty;
        public string categoryName { get; set; } = string.Empty; 
    }

    [Table("ecom_produt_extra_chetan")]
    public class EComProductExtraDetails
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int prodExtarDetaiId { get; set; }
        public int prodId { get; set; }
        public string descrition { get; set; } = string.Empty;
        public double price { get; set; }
        public double discount { get; set; } 
 
    }

    public class ProductViewModel
    {
        public int prodId { get; set; }
        public string prodName { get; set; } = string.Empty;
        public string shortName { get; set; } = string.Empty;
        public string mainImage { get; set; } = string.Empty;
        public string categoryName { get; set; } = string.Empty;
        public string descrition { get; set; } = string.Empty;
        public double price { get; set; }
        public double discount { get; set; }
    }
}
