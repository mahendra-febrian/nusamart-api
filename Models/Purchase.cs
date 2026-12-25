using System.ComponentModel.DataAnnotations.Schema;

namespace NusaMartApi.Models;

[Table("purchases")]
public class Purchase
{
    [Column("id")] public int Id { get; set; }
    [Column("purchase_no")] public string PurchaseNo { get; set; } = string.Empty;
    [Column("supplier_id")] public int SupplierId { get; set; }
    [Column("user_id")] public int UserId { get; set; }
    [Column("purchase_date")] public DateOnly PurchaseDate { get; set; }
    [Column("total")] public long Total { get; set; }

    public Supplier Supplier { get; set; } = null!;
    public User User { get; set; } = null!;
}