// EventEase - Controllers/EventTypesController.cs
// CLDV6211 Cloud Development A - Part 3
// Codi Le Grange Slimowitz
//
// CRUD for the EventType lookup table. Kept deliberately simple -
// just enough to satisfy "Add a new EventType lookup to your database
// with predefined categories" and let an admin manage them at runtime.
//
// DeleteConfirmed blocks deletion if any Event references this type -
// the same defensive pattern used in VenuesController in Part 2.

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class EventTypesController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public EventTypesController(ApplicationDbContext ctx) => _ctx = ctx;

        // GET: /EventTypes
        public async Task<IActionResult> Index()
        {
            var types = await _ctx.EventTypes
                .Include(t => t.Events)
                .OrderBy(t => t.Name)
                .ToListAsync();
            return View(types);
        }

        // GET: /EventTypes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var type = await _ctx.EventTypes
                .Include(t => t.Events)
                    .ThenInclude(e => e.Venue)
                .FirstOrDefaultAsync(t => t.EventTypeId == id);
            return type == null ? NotFound() : View(type);
        }

        // GET: /EventTypes/Create
        public IActionResult Create() => View();

        // POST: /EventTypes/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventType eventType)
        {
            if (!ModelState.IsValid) return View(eventType);

            _ctx.Add(eventType);
            await _ctx.SaveChangesAsync();
            TempData["Toast"] = $"success|Event type \"{eventType.Name}\" created.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /EventTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var type = await _ctx.EventTypes.FindAsync(id);
            return type == null ? NotFound() : View(type);
        }

        // POST: /EventTypes/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EventType eventType)
        {
            if (id != eventType.EventTypeId) return NotFound();
            if (!ModelState.IsValid) return View(eventType);

            try
            {
                _ctx.Update(eventType);
                await _ctx.SaveChangesAsync();
                TempData["Toast"] = "success|Event type updated.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_ctx.EventTypes.Any(t => t.EventTypeId == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /EventTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var type = await _ctx.EventTypes
                .Include(t => t.Events)
                .FirstOrDefaultAsync(t => t.EventTypeId == id);
            return type == null ? NotFound() : View(type);
        }

        // POST: /EventTypes/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var type = await _ctx.EventTypes
                .Include(t => t.Events)
                .FirstOrDefaultAsync(t => t.EventTypeId == id);

            if (type == null) return RedirectToAction(nameof(Index));

            // Block deletion if any events still classify as this type.
            if (type.Events.Any())
            {
                TempData["Toast"] =
                    $"error|Cannot delete \"{type.Name}\" - it is assigned to " +
                    $"{type.Events.Count} event(s). Reassign those events first.";
                return RedirectToAction(nameof(Index));
            }

            _ctx.EventTypes.Remove(type);
            await _ctx.SaveChangesAsync();
            TempData["Toast"] = "success|Event type deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}