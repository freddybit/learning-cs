using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthServer.models.entities;

[Index (nameof(Email), Name = "IX_Unique_Email", IsUnique = true)]
public class User {
    
    // Attributes
    
    [Key]
    public int Id { get; set; }

    [Required]
    public string Email { get; set; } 
    
    [Required]
    public string Firstname { get; set; }
    
    [Required]
    public string Lastname { get; set; }
    
    public ICollection<UserRole> UserRoles { get; set; }

}