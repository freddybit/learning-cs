using System.ComponentModel.DataAnnotations;

namespace JWTAuthServer.models.dto;

public class UserDto {
    
    [Required]
    public string Username { get; set; } 
    
    [Required]
    public string Password { get; set; }
    
}