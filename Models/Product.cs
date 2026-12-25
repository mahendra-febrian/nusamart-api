using System.ComponentModel.DataAnnotations.Schema;

namespace NusaMartApi.Models;

[Table("products")]
public class Product
{
    [Column("id")] public int Id { get; set; }
    [Column("sku")] public string Sku { get; set; } = string.Empty;
    [Column("name")] public string Name { get; set; } = string.Empty;
    [Column("category_id")] public int CategoryId { get; set; }
    [Column("price")] public long Price { get; set; }
    [Column("stock")] public long Stock { get; set; }
    [Column("min_stock")] public long MinStock { get; set; }
    [Column("image_url")] public string? ImageUrl { get; set; }
    [Column("deleted_at")] public DateTime? DeletedAt { get; set; }

    public Category Category { get; set; } = null!;
}
