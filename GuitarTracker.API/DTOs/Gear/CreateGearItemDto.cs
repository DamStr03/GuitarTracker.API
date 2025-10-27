using System.ComponentModel.DataAnnotations;

namespace GuitarTracker.API.DTOs.Gear
{
    public class CreateGearItemDto
    {
        [Required]
        public required string ItemType { get; set; }
        [Required]
        public required string Brand { get; set; }
        [Required]
        public required string Model { get; set; }
        public string? ImageUrl { get; set; }
    }
}
