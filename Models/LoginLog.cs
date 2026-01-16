using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Models
{
   public class LoginLog
  {
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }
     
    [ForeignKey("UserId")]
    public User? User { get; set; }

    public DateTime LoginTime { get; set; } = DateTime.UtcNow;

    public string IpAddress { get; set; } = string.Empty;

    public string DeviceInfo { get; set; } = string.Empty;
  }
}