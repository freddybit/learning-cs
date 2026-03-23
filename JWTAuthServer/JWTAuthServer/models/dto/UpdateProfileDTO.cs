using System.ComponentModel.DataAnnotations;

namespace JWTAuthServer.models.entities;

public class UpdateProfileDTO {
    
    [MaxLength(50, ErrorMessage = "Your First name should be equal or less than 50 characters")]
    public string Firstname { get; set; }
    
    [MaxLength(50, ErrorMessage = "Your Last name should be equal or less than 50 characters")]
    public string Lastname { get; set; }
    
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }
    
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    [MaxLength(100, ErrorMessage = "Password must be less than or equal to 100 characters.")]
    public string Password { get; set; } 
    
}