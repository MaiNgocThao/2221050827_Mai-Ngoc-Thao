using BaithiMVC.Data;
using BaithiMVC.Models;
using Microsoft.AspNetCore.Mvc;
using BaithiMVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BaithiMVC.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var requirement = await db.OutputRequirements.SingleAsync(x => x.Id == 1);
        var model = new DashboardViewModel
        {
            StudentCount = await db.Students.CountAsync(),
            ExamSessionCount = await db.ExamSessions.CountAsync(),
            ResultCount = await db.ExamResults.CountAsync(),
            MinimumScore = requirement.MinimumScore,
            PassedCount = requirement.MinimumScore.HasValue
                ? await db.Students.CountAsync(student => student.ExamResults.Any()
                    && student.ExamResults.OrderByDescending(result => result.ExamSession!.ExamDate)
                        .ThenByDescending(result => result.Id).Select(result => result.Score).FirstOrDefault()
                        >= requirement.MinimumScore.Value)
                : 0,
            RecentExams = await db.ExamSessions.OrderByDescending(x => x.ExamDate).Take(5)
                .Select(x => new ExamSummary { Name = x.Name, Language = x.Language, Date = x.ExamDate, Results = x.ExamResults.Count })
                .ToListAsync(),
            RecentResults = await db.ExamResults.OrderByDescending(x => x.Id).Take(6)
                .Select(x => new RecentResult
                {
                    StudentCode = x.Student!.StudentCode,
                    StudentName = x.Student.FullName,
                    ExamName = x.ExamSession!.Name,
                    Score = x.Score
                }).ToListAsync()
        };
        return View(model);
    }

    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
}
