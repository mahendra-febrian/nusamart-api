using System.ComponentModel.DataAnnotations.Schema;

namespace NusaMartApi.Models;

[Table("members")]
public class Member
{
    [Column("id")] public int Id { get; set; }
    [Column("member_code")] public string MemberCode { get; set; } = string.Empty;
    [Column("full_name")] public string FullName { get; set; } = string.Empty;
    [Column("phone")] public string Phone { get; set; } = string.Empty;
    [Column("points")] public int Points { get; set; }
    [Column("joined_date")] public DateOnly JoinedDate { get; set; }
}
