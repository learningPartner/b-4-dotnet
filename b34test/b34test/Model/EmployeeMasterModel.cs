using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace b34test.Model
{
    [Table("emp_tbl_chetan")]
    public class EmployeeMasterModel
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int empId { get; set; }
        public string empName { get; set; } = string.Empty;
        public string empMobile { get; set; } = string.Empty;
        public string empEmail { get; set; } = string.Empty; 
    }


    [Table("emp_identity_details_chetan")]
    public class EmployeeIdentityMasterModel
    {
        [Key]
        public int empId { get; set; }
        public string panCardNo { get; set; } = string.Empty;
        public string aadharCardNo { get; set; } = string.Empty;
        public string drivingLicinenceNo { get; set; } = string.Empty; 
    }

    public class EmpMasteViewModel
    {
        public int empId { get; set; }
        public string empName { get; set; } = string.Empty;
        public string empMobile { get; set; } = string.Empty;
        public string empEmail { get; set; } = string.Empty;
        public string panCardNo { get; set; } = string.Empty;
        public string aadharCardNo { get; set; } = string.Empty;
        public string drivingLicinenceNo { get; set; } = string.Empty;

    }


    public class EmployeeMasterModelDto
    {
         
        public int empId { get; set; }
        public string empName { get; set; } = string.Empty;
        public string empMobile { get; set; } = string.Empty;
        public string empEmail { get; set; } = string.Empty;
        
        public virtual  EmployeeIdentityMasterModel identity { get; set; }
    }
}
