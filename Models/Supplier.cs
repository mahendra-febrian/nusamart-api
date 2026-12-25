using System.ComponentModel.DataAnnotations.Schema;

namespace NusaMartApi.Models;

[Table("suppliers")]
public class Supplier
{
    [Column("id")] public int Id { get; set; }
    [Column("name")] public string Name { get; set; } = string.Empty;
    [Column("phone")] public string Phone { get; set; } = string.Empty;
    [Column("address")] public string Address { get; set; } = string.Empty;
}