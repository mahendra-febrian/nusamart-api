using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NusaMartApi.Data;
using NusaMartApi.DTOs;

namespace NusaMartApi.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly NusaMartDbContext _db;

    public ProductsController(NusaMartDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts(
        [FromQuery] string? search,
        [FromQuery(Name = "category_id")] int? categoryId,
        [FromQuery] int page = 1,
        [FromQuery] int size = 10)
    {
        page = page < 1 ? 1 : page;
        size = size < 1 ? 10 : size;

        var query = _db.Products
            .Include(p => p.Category)
            .Where(p => p.DeletedAt == null)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Sku.Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)size);

        var items = await query
            .OrderBy(p => p.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(p => new ProductDto(
                p.Id,
                p.Sku,
                p.Name,
                p.CategoryId,
                p.Category.Name,
                p.Price,
                p.Stock,
                p.MinStock,
                p.ImageUrl))
            .ToListAsync();

        return Ok(new PaginatedResponse<ProductDto>(items, page, size, totalItems, totalPages));
    }

    [HttpGet("{sku}")]
    public async Task<IActionResult> GetBySku(string sku)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .Where(p => p.DeletedAt == null && p.Sku == sku)
            .Select(p => new ProductDto(
                p.Id,
                p.Sku,
                p.Name,
                p.CategoryId,
                p.Category.Name,
                p.Price,
                p.Stock,
                p.MinStock,
                p.ImageUrl))
            .FirstOrDefaultAsync();

        if (product is null)
            return NotFound(new { message = "Product not found" });

        return Ok(product);
    }
}