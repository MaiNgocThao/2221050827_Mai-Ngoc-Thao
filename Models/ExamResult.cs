using System.ComponentModel.DataAnnotations;

namespace BaithiMVC.Models;

public class ExamResult
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Sinh viên")]
    public int StudentId { get; set; }
    public Student? Student { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Đợt thi")]
    public int ExamSessionId { get; set; }
    public ExamSession? ExamSession { get; set; }

    [Range(typeof(decimal), "0", "100")]
    [Display(Name = "Điểm (0-100)")]
    public decimal Score { get; set; }

    [StringLength(60)]
    [Display(Name = "Trình độ / chứng chỉ")]
    public string? Level { get; set; }

    [StringLength(500)]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }
}
