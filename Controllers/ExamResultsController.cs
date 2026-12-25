using BaithiMVC.Data;
using BaithiMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BaithiMVC.Controllers;

public class ExamResultsController(ApplicationDbContext db, ILogger<ExamResultsController> logger) : Controller
{
    public async Task<IActionResult> Index() => View(await db.ExamResults.AsNoTracking()
        .Include(x => x.Student).Include(x => x.ExamSession).OrderByDescending(x => x.Id).ToListAsync());

    public async Task<IActionResult> Create()
    {
        await PopulateLists();
        return View(new ExamResult());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExamResult result)
    {
        if (await db.ExamResults.AnyAsync(x => x.StudentId == result.StudentId && x.ExamSessionId == result.ExamSessionId))
            ModelState.AddModelError("", "Sinh viên đã có kết quả trong đợt thi này. Hãy sửa kết quả hiện có.");
        if (!ModelState.IsValid)
        {
            await PopulateLists(result.StudentId, result.ExamSessionId);
            return View(result);
        }
        db.ExamResults.Add(result);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Unable to create exam result for student {StudentId}", result.StudentId);
            ModelState.AddModelError("", "Không thể lưu kết quả. Hãy kiểm tra sinh viên, đợt thi và điểm.");
            await PopulateLists(result.StudentId, result.ExamSessionId);
            return View(result);
        }
        TempData["Success"] = "Đã ghi nhận kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await db.ExamResults.FindAsync(id);
        if (result is null) return NotFound();
        await PopulateLists(result.StudentId, result.ExamSessionId);
        return View(result);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ExamResult result)
    {
        if (id != result.Id) return BadRequest();
        if (await db.ExamResults.AnyAsync(x => x.Id != id && x.StudentId == result.StudentId && x.ExamSessionId == result.ExamSessionId))
            ModelState.AddModelError("", "Sinh viên đã có kết quả trong đợt thi này.");
        if (!ModelState.IsValid)
        {
            await PopulateLists(result.StudentId, result.ExamSessionId);
            return View(result);
        }
        db.Update(result);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Unable to update exam result {ResultId}", id);
            ModelState.AddModelError("", "Không thể cập nhật kết quả.");
            await PopulateLists(result.StudentId, result.ExamSessionId);
            return View(result);
        }
        TempData["Success"] = "Đã cập nhật kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var result = await db.ExamResults.AsNoTracking().Include(x => x.Student)
            .Include(x => x.ExamSession).FirstOrDefaultAsync(x => x.Id == id);
        return result is null ? NotFound() : View(result);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await db.ExamResults.FindAsync(id);
        if (result is null) return NotFound();
        db.ExamResults.Remove(result);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLists(int? studentId = null, int? examSessionId = null)
    {
        ViewBag.StudentId = new SelectList(await db.Students.AsNoTracking().OrderBy(x => x.StudentCode)
            .Select(x => new { x.Id, Label = x.StudentCode + " - " + x.FullName }).ToListAsync(), "Id", "Label", studentId);
        ViewBag.ExamSessionId = new SelectList(await db.ExamSessions.AsNoTracking().OrderByDescending(x => x.ExamDate)
            .Select(x => new { x.Id, Label = x.Name + " (" + x.ExamDate.ToString("dd/MM/yyyy") + ")" }).ToListAsync(), "Id", "Label", examSessionId);
    }
}
