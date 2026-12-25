using System.ComponentModel.DataAnnotations.Schema;

namespace NusaMartApi.Models;

[Table("sale_details")]
public class SaleDetail
{
    [Column("id")] public int Id { get; set; }
    [Column("sale_id")] public int SaleId { get; set; }
    [Column("product_id")] public int ProductId { get; set; }
    [Column("qty")] public long Qty { get; set; }
    [Column("unit_price")] public long UnitPrice { get; set; }

    public Sale Sale { get; set; } = null!;
    public Product Product { get; set; } = null!;
}