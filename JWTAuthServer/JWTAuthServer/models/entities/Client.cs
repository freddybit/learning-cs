using System.ComponentModel.DataAnnotations;

namespace JWTAuthServer.models.entities;

public class Client {
    
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string ClientId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    [MaxLength(200)]
    public string ClientUrl { get; set; }
}