using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace b34test.Model
{
    [Table("e_Customer_chetan")]
    public class CustomerModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int custId { get; set; }

        [Required] 
        public string name { get; set; } = string.Empty;
         
        public string email { get; set; } = string.Empty;

        public string mobile { get; set; } = string.Empty;
    }

    [Table("e_customer_addrees_chetan")]
    public class CustomerAddress
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int addressId { get; set; }

        [Required]
        public int custId { get; set; }

        [Required]
        [StringLength(100)]
        public string title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string city { get; set; } = string.Empty;

        [StringLength(6)]
        public string pincode { get; set; } = string.Empty;

        [StringLength(1000)]
        public string address { get; set; } = string.Empty;
    }

    public class CustomerViewModel
    { 
        public int custId { get; set; } 
        public string name { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;

        public string mobile { get; set; } = string.Empty;

        public List<CustomerAddress> address { get; set; }
    }
}
