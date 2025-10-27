using System.ComponentModel.DataAnnotations;

namespace GuitarTracker.API.DTOs.Auth;

public class LoginDto
{
    [Required]
    public required string Username { get; set; }

    [Required]
    public required string Password { get; set; }
}