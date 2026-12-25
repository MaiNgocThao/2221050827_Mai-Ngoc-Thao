using BaithiMVC.Data;
using BaithiMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaithiMVC.Controllers;

public class RequirementsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.OutputRequirements.SingleAsync(x => x.Id == 1));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(OutputRequirement requirement)
    {
        var saved = await db.OutputRequirements.SingleAsync(x => x.Id == 1);
        if (!ModelState.IsValid) return View(saved);
        saved.MinimumScore = requirement.MinimumScore;
        saved.Basis = requirement.Basis;
        saved.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã lưu mức yêu cầu. Trạng thái chuẩn đầu ra được tính theo cấu hình này.";
        return RedirectToAction(nameof(Index));
    }
}
