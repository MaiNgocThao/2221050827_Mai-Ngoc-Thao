using BaithiMVC.Data;
using BaithiMVC.Models;
using BaithiMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaithiMVC.Controllers;

public class StudentsController(ApplicationDbContext db, ILogger<StudentsController> logger) : Controller
{
    private const int PageSize = 10;

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        page = Math.Max(1, page);
        var query = db.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.StudentCode.Contains(term) || s.FullName.Contains(term)
                || s.Faculty.Contains(term) || s.Major.Contains(term));
        }

        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        page = Math.Min(page, totalPages);
        var model = new StudentIndexViewModel
        {
            Search = search,
            Page = page,
            TotalCount = total,
            MinimumScore = await db.OutputRequirements.Where(x => x.Id == 1)
                .Select(x => x.MinimumScore).SingleAsync(),
            TotalPages = totalPages,
            Students = await query.Include(s => s.ExamResults).ThenInclude(r => r.ExamSession)
                .OrderBy(s => s.StudentCode).Skip((page - 1) * PageSize)
                .Take(PageSize).ToListAsync()
        };
        return View(model);
    }

    public IActionResult Create() => View(new Student { EnrollmentYear = DateTime.Today.Year });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        if (await db.Students.AnyAsync(s => s.StudentCode == student.StudentCode))
            ModelState.AddModelError(nameof(student.StudentCode), "Mã sinh viên đã tồn tại.");
        if (!ModelState.IsValid) return View(student);
        db.Students.Add(student);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Unable to create student {StudentCode}", student.StudentCode);
            ModelState.AddModelError(nameof(student.StudentCode), "Không thể lưu sinh viên. Vui lòng kiểm tra mã sinh viên.");
            return View(student);
        }
        TempData["Success"] = "Đã thêm sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await db.Students.FindAsync(id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id) return BadRequest();
        if (await db.Students.AnyAsync(s => s.Id != id && s.StudentCode == student.StudentCode))
            ModelState.AddModelError(nameof(student.StudentCode), "Mã sinh viên đã tồn tại.");
        if (!ModelState.IsValid) return View(student);
        db.Entry(student).State = EntityState.Modified;
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Unable to update student {StudentId}", id);
            ModelState.AddModelError("", "Không thể lưu thay đổi sinh viên.");
            return View(student);
        }
        TempData["Success"] = "Đã cập nhật sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await db.Students.Include(s => s.ExamResults).FirstOrDefaultAsync(s => s.Id == id);
        if (student is null) return NotFound();
        if (student.ExamResults.Count != 0)
        {
            TempData["Error"] = "Không thể xóa sinh viên đã có kết quả thi.";
            return RedirectToAction(nameof(Index));
        }
        db.Students.Remove(student);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa sinh viên.";
        return RedirectToAction(nameof(Index));
    }
}
