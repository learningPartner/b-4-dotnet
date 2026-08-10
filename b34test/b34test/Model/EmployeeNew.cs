using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace b34test.Model
{
    [Table("Employee_Chetan_new")]
    public class EmployeeNew
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmpId { get; set; }
        [Required]
        [MaxLength(100)]
        public string EmpName { get; set; } = string.Empty;

        [Required(ErrorMessage ="This Is Required")]
        [MaxLength(10,ErrorMessage ="Maz 10 Char Needed")]
        [MinLength(10)]
        public string EmpMobile { get; set; } = string.Empty;

        [MaxLength(100)]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Email must contain a valid domain structure.")]
        public string EmpEmail { get; set; } = string.Empty;

        [MaxLength(100)]
        public string EmpCity { get; set; } = string.Empty;

        [MaxLength(6)]
        public string EmpPinCode{ get; set; } = string.Empty;

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
