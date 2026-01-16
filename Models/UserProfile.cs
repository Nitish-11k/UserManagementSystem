using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Models
{
    public class UserProfile
    {
      [Key]
      public int Id { get; set; }
    
      [Required]
      public int UserId { get; set; }

      [ForeignKey("UserId")]
      public User? User { get; set; } 
    
      public string CompanyName { get; set; } = string.Empty;
      public string Phone { get; set; } = string.Empty;
      public string Country { get; set; } = string.Empty;
      public string PlanType { get; set; } = "Free";
    }
}