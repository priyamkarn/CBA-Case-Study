using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CaseStudy.Api.Models;

[Table("assignments")]
public class Assignment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public List<string> Questions { get; set; } = new();

    [JsonIgnore]
    public List<Solution> Solutions { get; set; } = new();
}
