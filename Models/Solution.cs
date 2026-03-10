using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CaseStudy.Api.Models;

[Table("solutions")]
public class Solution
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [JsonIgnore]
    public Assignment Assignment { get; set; } = null!;
    public long AssignmentId { get; set; }

    public User Student { get; set; } = null!;
    public int StudentId { get; set; }

    public List<string> Answers { get; set; } = new();

    public int? Marks { get; set; }
}
