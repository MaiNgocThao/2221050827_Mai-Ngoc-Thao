using BaithiMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace BaithiMVC.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<ExamSession> ExamSessions => Set<ExamSession>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();
    public DbSet<OutputRequirement> OutputRequirements => Set<OutputRequirement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ExamResult>().Property(x => x.Score).HasPrecision(5, 2);
        modelBuilder.Entity<OutputRequirement>().Property(x => x.MinimumScore).HasPrecision(5, 2);
        modelBuilder.Entity<Student>().HasIndex(s => s.StudentCode).IsUnique();
        modelBuilder.Entity<ExamResult>()
            .HasIndex(r => new { r.StudentId, r.ExamSessionId }).IsUnique();
        modelBuilder.Entity<ExamResult>()
            .HasOne(r => r.Student).WithMany(s => s.ExamResults)
            .HasForeignKey(r => r.StudentId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ExamResult>()
            .HasOne(r => r.ExamSession).WithMany(e => e.ExamResults)
            .HasForeignKey(r => r.ExamSessionId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OutputRequirement>().HasData(new OutputRequirement
        {
            Id = 1,
            MinimumScore = null,
            Basis = "Chưa cấu hình. Vui lòng nhập mức yêu cầu theo văn bản được phê duyệt.",
            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, StudentCode = "SV26001", FullName = "Nguyễn Minh Anh", Faculty = "Công nghệ thông tin", Major = "Công nghệ phần mềm", Email = "sv26001@example.edu.vn", EnrollmentYear = 2026 },
            new Student { Id = 2, StudentCode = "SV26002", FullName = "Trần Gia Bảo", Faculty = "Kinh tế", Major = "Quản trị kinh doanh", Email = "sv26002@example.edu.vn", EnrollmentYear = 2026 },
            new Student { Id = 3, StudentCode = "SV26003", FullName = "Lê Thu Hà", Faculty = "Môi trường", Major = "Kỹ thuật môi trường", Email = "sv26003@example.edu.vn", EnrollmentYear = 2025 }
        );
        modelBuilder.Entity<ExamSession>().HasData(
            new ExamSession { Id = 1, Name = "Đợt khảo sát tiếng Anh 01/2026", Language = "Tiếng Anh", ExamDate = new DateTime(2026, 1, 15), Location = "HUMG" },
            new ExamSession { Id = 2, Name = "Đợt khảo sát tiếng Trung 02/2026", Language = "Tiếng Trung", ExamDate = new DateTime(2026, 2, 20), Location = "HUMG" }
        );
        modelBuilder.Entity<ExamResult>().HasData(
            new ExamResult { Id = 1, StudentId = 1, ExamSessionId = 1, Score = 78, Level = "B1" },
            new ExamResult { Id = 2, StudentId = 2, ExamSessionId = 1, Score = 54, Level = "A2" },
            new ExamResult { Id = 3, StudentId = 3, ExamSessionId = 2, Score = 82, Level = "B2" }
        );
    }
}
