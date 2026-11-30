using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NerdDinner.Models;

namespace NerdDinner.Controllers;

public class DinnersController : Controller
{
    private const int PageSize = 25;
    private readonly NerdDinnerContext db;

    public DinnersController(NerdDinnerContext context) => db = context;

    public async Task<IActionResult> Index(int? page)
    {
        var pageIndex = page ?? 1;
        var query = db.Dinners.Include(d => d.RSVPs).Where(d => d.EventDate >= DateTime.Now).OrderBy(d => d.EventDate);
        var total = await query.CountAsync();
        var items = await query.Skip((pageIndex - 1) * PageSize).Take(PageSize).ToListAsync();
        return View(new PagedList<Dinner>(items, pageIndex, PageSize, total));
    }

    public async Task<IActionResult> Details(int id)
    {
        var dinner = await db.Dinners.Include(d => d.RSVPs).FirstOrDefaultAsync(d => d.DinnerID == id);
        return dinner is null ? NotFound() : View(dinner);
    }

    [Authorize]
    public IActionResult Create() => View(new Dinner { EventDate = DateTime.Now.AddDays(7), HostedBy = User.Identity?.Name ?? string.Empty });

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Dinner dinner)
    {
        if (ModelState.IsValid)
        {
            dinner.HostedBy = User.Identity?.Name ?? string.Empty;
            dinner.RSVPs = new List<RSVP> { new() { AttendeeName = dinner.HostedBy } };
            db.Dinners.Add(dinner);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(dinner);
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var dinner = await db.Dinners.FindAsync(id);
        if (dinner is null) return NotFound();
        return dinner.IsHostedBy(User.Identity?.Name) ? View(dinner) : View("InvalidOwner");
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Dinner dinner)
    {
        if (!dinner.IsHostedBy(User.Identity?.Name)) return View("InvalidOwner");
        if (ModelState.IsValid)
        {
            db.Entry(dinner).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(dinner);
    }

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var dinner = await db.Dinners.FindAsync(id);
        if (dinner is null) return NotFound();
        return dinner.IsHostedBy(User.Identity?.Name) ? View(dinner) : View("InvalidOwner");
    }

    [HttpPost, ActionName("Delete"), Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var dinner = await db.Dinners.FindAsync(id);
        if (dinner is null) return NotFound();
        if (!dinner.IsHostedBy(User.Identity?.Name)) return View("InvalidOwner");
        db.Dinners.Remove(dinner);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
