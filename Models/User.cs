using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        public string Role {get; set;} = "User";

        public string Status {get; set;} = "Active";

        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
        public DateTime? LastLogin {get; set;}

        public UserProfile? Profile {get; set;}

        public List<LoginLog> LoginLogs {get; set;} = new();
        
    }
}