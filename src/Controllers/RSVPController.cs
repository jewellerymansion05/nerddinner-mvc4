using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NerdDinner.Models;

namespace NerdDinner.Controllers;

[Authorize]
public class RSVPController : Controller
{
    private readonly NerdDinnerContext db;
    public RSVPController(NerdDinnerContext context) => db = context;

    public async Task<IActionResult> Register(int id)
    {
        await RegisterForDinner(id);
        return RedirectToAction("Details", "Dinners", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> RegisterAjax(int id)
    {
        await RegisterForDinner(id);
        return Content("Thanks - we'll see you there!");
    }

    [HttpPost]
    public async Task<IActionResult> CancelAjax(int id)
    {
        var dinner = await db.Dinners.Include(d => d.RSVPs).FirstOrDefaultAsync(d => d.DinnerID == id);
        var rsvp = dinner?.RSVPs.SingleOrDefault(r => r.AttendeeName == User.Identity?.Name);
        if (rsvp is not null)
        {
            db.RSVPs.Remove(rsvp);
            await db.SaveChangesAsync();
        }
        return Content("Sorry you can't make it!");
    }

    private async Task RegisterForDinner(int id)
    {
        var dinner = await db.Dinners.Include(d => d.RSVPs).FirstOrDefaultAsync(d => d.DinnerID == id);
        if (dinner is not null && !dinner.IsUserRegistered(User.Identity?.Name))
        {
            dinner.RSVPs.Add(new RSVP { DinnerID = id, AttendeeName = User.Identity?.Name ?? string.Empty });
            await db.SaveChangesAsync();
        }
    }
}
