using System.ComponentModel.DataAnnotations;

namespace SocialApp.Api.DTOs;

public class RegisterDto
{
    [Required]
    public required string Username { get; set; }

    [Required]
    public required string Password { get; set; }
}
