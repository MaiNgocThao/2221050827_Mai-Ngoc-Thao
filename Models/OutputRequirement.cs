using System.ComponentModel.DataAnnotations;

namespace BaithiMVC.Models;

public class OutputRequirement
{
    public int Id { get; set; }

    [Range(typeof(decimal), "0", "100")]
    [Display(Name = "Điểm tối thiểu (thang 100)")]
    public decimal? MinimumScore { get; set; }

    [StringLength(500)]
    [Display(Name = "Căn cứ / ghi chú")]
    public string? Basis { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
