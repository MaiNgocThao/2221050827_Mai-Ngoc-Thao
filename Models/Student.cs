using System.ComponentModel.DataAnnotations;

namespace BaithiMVC.Models;

public class Student
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "Mã sinh viên")]
    public string StudentCode { get; set; } = "";

    [Required, StringLength(120)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = "";

    [Required, StringLength(120)]
    [Display(Name = "Khoa")]
    public string Faculty { get; set; } = "";

    [Required, StringLength(120)]
    [Display(Name = "Ngành")]
    public string Major { get; set; } = "";

    [EmailAddress, StringLength(254)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Range(2000, 2100)]
    [Display(Name = "Năm nhập học")]
    public int EnrollmentYear { get; set; }

    public ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();
}
