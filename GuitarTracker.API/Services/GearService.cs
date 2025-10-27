using GuitarTracker.API.DTOs;
using GuitarTracker.API.DTOs.Gear;
using GuitarTracker.Infrastructure.Data;
using GuitarTracker.Infrastructure.Entities.Gear;
using Microsoft.EntityFrameworkCore;

namespace GuitarTracker.API.Services;

public class GearService
{
    private readonly DataContext _context;

    public GearService(DataContext context)
    {
        _context = context;
    }

    public async Task<List<GearItemDto>> GetUserGearAsync(string userId)
    {
        return await _context.GearItems
            .Where(g => g.OwnerId == userId)
            .Select(g => new GearItemDto
            {
                Id = g.Id,
                ItemType = g.ItemType,
                Brand = g.Brand,
                Model = g.Model,
                ImageUrl = g.ImageUrl
            })
            .ToListAsync();
    }

    public async Task<GearItem> AddGearItemAsync(GearItem newItem)
    {
        await _context.GearItems.AddAsync(newItem);
        await _context.SaveChangesAsync();
        return newItem;
    }

    public async Task<GearItem?> GetGearItemByIdAsync(int id)
    {
        return await _context.GearItems.FindAsync(id);
    }
    public async Task UpdateGearItemAsync(GearItem gearItem)
    {
        _context.GearItems.Update(gearItem);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteGearItemAsync(GearItem gearItem)
    {
        _context.GearItems.Remove(gearItem);
        await _context.SaveChangesAsync();
    }
}