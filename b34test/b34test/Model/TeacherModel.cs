using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace b34test.Model
{
    [Table("teacher_chetan")]
    public class TeacherModel
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int teacherId { get; set; }
        [Required]
        [MaxLength(50)]
        public string teacherName { get; set; } = string.Empty;
        [Required]
        [MaxLength(10)]
        [MinLength(10)]
        public string contactNo{ get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string city { get; set; } = string.Empty; 
    }
}
