using System.ComponentModel.DataAnnotations.Schema;

namespace NusaMartApi.Models;

[Table("categories")]
public class Category
{
    [Column("id")] public int Id { get; set; }
    [Column("name")] public string Name { get; set; } = string.Empty;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
