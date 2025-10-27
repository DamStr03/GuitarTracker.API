using System.Security.Claims;
using GuitarTracker.API.DTOs.Gear;
using GuitarTracker.API.Services;
using GuitarTracker.Infrastructure.Entities.Gear;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuitarTracker.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class GearController : ControllerBase
{
    private readonly GearService _gearService;

    public GearController(GearService gearService)
    {
        _gearService = gearService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GearItemDto>>> GetMyGear()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var gearItems = await _gearService.GetUserGearAsync(userId);
        return Ok(gearItems);
    }

    [HttpPost]
    public async Task<ActionResult<GearItemDto>> AddGearItem(CreateGearItemDto createDto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var newItem = new GearItem
        {
            ItemType = createDto.ItemType,
            Brand = createDto.Brand,
            Model = createDto.Model,
            ImageUrl = createDto.ImageUrl,
            OwnerId = userId
        };

        await _gearService.AddGearItemAsync(newItem);

        var dtoToReturn = new GearItemDto
        {
            Id = newItem.Id,
            ItemType = newItem.ItemType,
            Brand = newItem.Brand,
            Model = newItem.Model,
            ImageUrl = newItem.ImageUrl
        };

        return CreatedAtAction(nameof(GetMyGear), dtoToReturn);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGearItem(int id, CreateGearItemDto updateDto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var gearItem = await _gearService.GetGearItemByIdAsync(id);

        if (gearItem == null)
        {
            return NotFound();
        }

        if (gearItem.OwnerId != userId)
        {
            return Forbid(); // Sécurité : l'utilisateur ne peut modifier que son propre équipement
        }

        gearItem.ItemType = updateDto.ItemType;
        gearItem.Brand = updateDto.Brand;
        gearItem.Model = updateDto.Model;
        gearItem.ImageUrl = updateDto.ImageUrl;

        await _gearService.UpdateGearItemAsync(gearItem);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGearItem(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var gearItem = await _gearService.GetGearItemByIdAsync(id);

        if (gearItem == null)
        {
            return NotFound();
        }

        if (gearItem.OwnerId != userId)
        {
            return Forbid();
        }

        await _gearService.DeleteGearItemAsync(gearItem);

        return NoContent();
    }
}