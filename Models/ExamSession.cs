using System.ComponentModel.DataAnnotations;

namespace BaithiMVC.Models;

public class ExamSession
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Tên đợt thi")]
    public string Name { get; set; } = "";

    [Required, StringLength(60)]
    [Display(Name = "Ngôn ngữ")]
    public string Language { get; set; } = "";

    [DataType(DataType.Date)]
    [Display(Name = "Ngày thi")]
    public DateTime ExamDate { get; set; } = DateTime.Today;

    [StringLength(200)]
    [Display(Name = "Địa điểm")]
    public string? Location { get; set; }

    public ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();
}
