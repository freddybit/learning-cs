using System.ComponentModel.DataAnnotations;

namespace JWTAuthServer.models.entities;

public class Role {
    
    // Attributes
    
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }
    
    [MaxLength(250)]
    public string? RoleDescription { get; set; }
    
    public ICollection<UserRole> UserRoles { get; set; }
    
}