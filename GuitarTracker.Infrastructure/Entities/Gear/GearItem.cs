using GuitarTracker.Infrastructure.Entities.User;

namespace GuitarTracker.Infrastructure.Entities.Gear;

public class GearItem
{
    public int Id { get; set; }

    //  "Guitare", "Ampli", "Pédale"
    public required string ItemType { get; set; }

    // "Ibanez", "Mayones", "EVH"
    public required string Brand { get; set; }

    // "JBM1000", "Regius", "5150"
    public required string Model { get; set; }

    public string? ImageUrl { get; set; }

    // Relation : à quel utilisateur appartient cet équipement ?
    public required string OwnerId { get; set; }
    public AppUser? Owner { get; set; }
}