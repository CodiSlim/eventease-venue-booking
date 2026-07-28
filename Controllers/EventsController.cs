// EventEase - Controllers/EventsController.cs
// CLDV6211 Cloud Development A - Part 1 (extended for Part 2)
// Codi Le Grange Slimowitz
//
// Full CRUD for Events.
// Events link to Venues via VenueId so Create/Edit forms
// also need a venue dropdown populated from the database.
//
// Part 2 changes:
//   - Inject IBlobService and use it on Create/Edit for image uploads.
//   - DeleteConfirmed blocks deletion if the event has active bookings.

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using EventEase.Services;

namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        private readonly IBlobService _blobs;

        public EventsController(ApplicationDbContext ctx, IBlobService blobs)
        {
            _ctx = ctx;
            _blobs = blobs;
        }

        // GET: /Events?search=summit
        public async Task<IActionResult> Index(string? search)
        {
            // Include Venue so its name is available in the view
            var query = _ctx.Events.Include(e => e.Venue).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e =>
                    e.Name.Contains(search) ||
                    (e.Venue != null && e.Venue.Name.Contains(search)));

            ViewBag.Search = search;
            return View(await query.OrderBy(e => e.StartDate).ToListAsync());
        }

        // GET: /Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var ev = await _ctx.Events
                .Include(e => e.Venue)
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.EventId == id);
            return ev == null ? NotFound() : View(ev);
        }

        // GET: /Events/Create
        public IActionResult Create()
        {
            PopulateVenueDropdown();
            return View();
        }

        // POST: /Events/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event ev)
        {
            // Custom cross-field validation - data annotations can't compare two fields
            if (ev.EndDate <= ev.StartDate)
                ModelState.AddModelError("EndDate", "End date must be after the start date.");

            if (!ModelState.IsValid)
            {
                // Must re-populate dropdown - ViewBag doesn't survive the round trip
                PopulateVenueDropdown();
                return View(ev);
            }

            // Part 2 — handle uploaded image
            if (ev.ImageFile != null)
            {
                try
                {
                    ev.ImageUrl = await _blobs.UploadAsync(ev.ImageFile);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(nameof(Event.ImageFile), ex.Message);
                    PopulateVenueDropdown();
                    return View(ev);
                }
            }

            _ctx.Add(ev);
            await _ctx.SaveChangesAsync();
            TempData["Toast"] = $"success|Event \"{ev.Name}\" created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var ev = await _ctx.Events.FindAsync(id);
            if (ev == null) return NotFound();
            PopulateVenueDropdown(ev.VenueId); // pre-select current venue
            return View(ev);
        }

        // POST: /Events/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event ev)
        {
            if (id != ev.EventId) return NotFound();

            if (ev.EndDate <= ev.StartDate)
                ModelState.AddModelError("EndDate", "End date must be after the start date.");

            if (!ModelState.IsValid)
            {
                PopulateVenueDropdown(ev.VenueId);
                return View(ev);
            }

            // Part 2 — replace image if a new file was uploaded
            if (ev.ImageFile != null)
            {
                try
                {
                    var oldUrl = await _ctx.Events
                        .Where(e => e.EventId == id)
                        .Select(e => e.ImageUrl)
                        .FirstOrDefaultAsync();

                    ev.ImageUrl = await _blobs.UploadAsync(ev.ImageFile);
                    await _blobs.DeleteAsync(oldUrl);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(nameof(Event.ImageFile), ex.Message);
                    PopulateVenueDropdown(ev.VenueId);
                    return View(ev);
                }
            }

            try
            {
                _ctx.Update(ev);
                await _ctx.SaveChangesAsync();
                TempData["Toast"] = "success|Event updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_ctx.Events.Any(e => e.EventId == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var ev = await _ctx.Events
                .Include(e => e.Venue)
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.EventId == id);
            return ev == null ? NotFound() : View(ev);
        }

        // POST: /Events/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _ctx.Events
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (ev == null) return RedirectToAction(nameof(Index));

            // Part 2 — block deletion when active bookings exist.
            if (ev.Bookings.Any())
            {
                TempData["Toast"] =
                    $"error|Cannot delete \"{ev.Name}\" — it has " +
                    $"{ev.Bookings.Count} active booking(s). " +
                    $"Cancel those bookings first.";
                return RedirectToAction(nameof(Index));
            }

            await _blobs.DeleteAsync(ev.ImageUrl);

            _ctx.Events.Remove(ev);
            await _ctx.SaveChangesAsync();
            TempData["Toast"] = "success|Event deleted.";
            return RedirectToAction(nameof(Index));
        }

        // Builds the venue dropdown for Create/Edit forms.
        // Extracted to a private method because four actions all need it - DRY principle.
        // selectedId pre-selects the current venue on Edit forms.
        private void PopulateVenueDropdown(int selectedId = 0)
        {
            ViewBag.Venues = new SelectList(
                _ctx.Venues.OrderBy(v => v.Name),
                "VenueId", "Name", selectedId);
        }
    }
}
