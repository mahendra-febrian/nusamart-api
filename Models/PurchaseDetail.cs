using System.ComponentModel.DataAnnotations.Schema;

namespace NusaMartApi.Models;

[Table("purchase_details")]
public class PurchaseDetail
{
    [Column("id")] public int Id { get; set; }
    [Column("purchase_id")] public int PurchaseId { get; set; }
    [Column("product_id")] public int ProductId { get; set; }
    [Column("qty")] public long Qty { get; set; }
    [Column("unit_cost")] public long UnitCost { get; set; }
}