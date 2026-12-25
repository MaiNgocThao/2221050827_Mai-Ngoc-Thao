using BaithiMVC.Models;

namespace BaithiMVC.ViewModels;

public class StudentIndexViewModel
{
    public List<Student> Students { get; set; } = new();
    public string? Search { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public decimal? MinimumScore { get; set; }
}
