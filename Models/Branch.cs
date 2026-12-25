using System.ComponentModel.DataAnnotations.Schema;

namespace NusaMartApi.Models;

[Table("branches")]
public class Branch
{
    [Column("id")] public int Id { get; set; }
    [Column("code")] public string Code { get; set; } = string.Empty;
    [Column("name")] public string Name { get; set; } = string.Empty;
    [Column("city")] public string City { get; set; } = string.Empty;
}
