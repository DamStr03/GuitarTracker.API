namespace GuitarTracker.API.DTOs.Gear
{
    public class GearItemDto
    {
        public int Id { get; set; }
        public required string ItemType { get; set; }
        public required string Brand { get; set; }
        public required string Model { get; set; }
        public string? ImageUrl { get; set; }
    }
}
