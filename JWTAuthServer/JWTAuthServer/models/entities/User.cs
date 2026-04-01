using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthServer.models.entities;

public class User {
    
    // Attributes
    
    [Key]
    public int Id { get; set; } 

    [Required]
    public string Username { get; set; } 
    
    [Required]
    public string PasswordHash { get; set; }

}