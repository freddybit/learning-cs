using System.ComponentModel.DataAnnotations;

namespace JWTAuthServer.models.dto;

public class RegisterDTO {
    
    
    [Required(ErrorMessage = "Error, First name is required")]
    [MaxLength(50, ErrorMessage = "Your First name should be equal or less than 50 characters")]
    public string Firstname { get; set; }
    
    [Required(ErrorMessage = "Error, Last name is required")]
    [MaxLength(50, ErrorMessage = "Your Last name should be equal or less than 50 characters")]
    public string Lastname { get; set; }
    
    [Required(ErrorMessage = "Your Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }
    
    [Required(ErrorMessage = "Password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    [MaxLength(100, ErrorMessage = "Password must be less than or equal to 100 characters.")]
    public string Password { get; set; } 
    
}