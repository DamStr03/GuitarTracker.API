using System.ComponentModel.DataAnnotations;

namespace GuitarTracker.API.DTOs.Auth;

public class RegisterDto
{
    [Required]
    public required string Username { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }

    [Required]
    [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas.")]
    public required string ConfirmPassword { get; set; }
    public string? PhoneNumber { get; set; }
}