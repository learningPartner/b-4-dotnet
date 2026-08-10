using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace b34test.Model
{


    [Table("Users_Chetan")]
    public class UserModel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        [Required]
        [MaxLength(50)]
        public string UserName { get; set; } = string.Empty;
        [Required]
        [MaxLength(10)]
        [MinLength(10)]
        public string Mobile { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public string? RefreshToken { get; set; } = string.Empty;
    }

    public class LogineModel
    {
          public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UpdatePasswordModel
    {
        public int UserId { get; set; }
        public string Password { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
    public class RefreshRequestModel
    {
        public string RefreshToken { get; set; } = default!;
    }



}
