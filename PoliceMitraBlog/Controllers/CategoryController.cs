using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceMitraBlog.Data;
using PoliceMitraBlog.Models;

namespace PoliceMitraBlog.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Categories/[action]/{id?}")]
public class CategoryController(ApplicationDbContext context, ILogger<CategoryController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await context.Categories
            .AsNoTracking()
            .Include(c => c.Posts)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View("~/Views/Admin/Categories/Index.cshtml", categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("~/Views/Admin/Categories/Create.cshtml");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (ModelState.IsValid)
        {
            context.Categories.Add(category);
            await context.SaveChangesAsync();
            logger.LogInformation("Category created: {Name}", category.Name);
            return RedirectToAction(nameof(Index));
        }

        return View("~/Views/Admin/Categories/Create.cshtml", category);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var category = await context.Categories.FindAsync(id);
        if (category is null)
            return NotFound();

        return View("~/Views/Admin/Categories/Edit.cshtml", category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                context.Update(category);
                await context.SaveChangesAsync();
                logger.LogInformation("Category updated: {Name} (Id: {Id})", category.Name, category.Id);
            }
            catch (DbUpdateConcurrencyException) when (!context.Categories.Any(c => c.Id == category.Id))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        return View("~/Views/Admin/Categories/Edit.cshtml", category);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var category = await context.Categories
            .AsNoTracking()
            .Include(c => c.Posts)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return NotFound();

        return View("~/Views/Admin/Categories/Delete.cshtml", category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category is not null)
        {
            context.Categories.Remove(category);
            await context.SaveChangesAsync();
            logger.LogInformation("Category deleted: {Name} (Id: {Id})", category.Name, category.Id);
        }

        return RedirectToAction(nameof(Index));
    }
}
