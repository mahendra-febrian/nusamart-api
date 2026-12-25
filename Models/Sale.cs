using System.ComponentModel.DataAnnotations.Schema;

namespace NusaMartApi.Models;

[Table("sales")]
public class Sale
{
    [Column("id")] public int Id { get; set; }
    [Column("invoice_no")] public string InvoiceNo { get; set; } = string.Empty;
    [Column("branch_id")] public int BranchId { get; set; }
    [Column("user_id")] public int UserId { get; set; }
    [Column("member_id")] public int? MemberId { get; set; }
    [Column("sale_date")] public DateOnly SaleDate { get; set; }
    [Column("subtotal")] public long Subtotal { get; set; }
    [Column("discount")] public int Discount { get; set; }
    [Column("total")] public long Total { get; set; }
    [Column("payment_method")] public string PaymentMethod { get; set; } = string.Empty;

    public Branch Branch { get; set; } = null!;
    public User User { get; set; } = null!;
    public Member? Member { get; set; }
    public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
}
