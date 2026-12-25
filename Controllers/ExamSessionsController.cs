using BaithiMVC.Data;
using BaithiMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaithiMVC.Controllers;

public class ExamSessionsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.ExamSessions.AsNoTracking().OrderByDescending(x => x.ExamDate).ToListAsync());

    public IActionResult Create() => View(new ExamSession());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExamSession examSession)
    {
        if (!ModelState.IsValid) return View(examSession);
        db.ExamSessions.Add(examSession);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã tạo đợt thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var exam = await db.ExamSessions.FindAsync(id);
        return exam is null ? NotFound() : View(exam);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ExamSession examSession)
    {
        if (id != examSession.Id) return BadRequest();
        if (!ModelState.IsValid) return View(examSession);
        db.Update(examSession);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật đợt thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var exam = await db.ExamSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return exam is null ? NotFound() : View(exam);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var exam = await db.ExamSessions.Include(x => x.ExamResults).FirstOrDefaultAsync(x => x.Id == id);
        if (exam is null) return NotFound();
        if (exam.ExamResults.Count != 0)
        {
            TempData["Error"] = "Không thể xóa đợt thi đã có kết quả. Hãy xóa kết quả liên quan trước.";
            return RedirectToAction(nameof(Index));
        }
        db.ExamSessions.Remove(exam);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa đợt thi.";
        return RedirectToAction(nameof(Index));
    }
}
