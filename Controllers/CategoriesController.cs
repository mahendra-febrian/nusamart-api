using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NusaMartApi.Data;
using NusaMartApi.DTOs;

namespace NusaMartApi.Controllers;

[ApiController]
[Route("categories")]
public class CategoriesController : ControllerBase
{
    private readonly NusaMartDbContext _db;

    public CategoriesController(NusaMartDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _db.Categories
            .OrderBy(c => c.Id)
            .Select(c => new CategoryDto(c.Id, c.Name))
            .ToListAsync();

        return Ok(categories);
    }
}