// EventEase - Controllers/VenuesController.cs
// CLDV6211 Cloud Development A - Part 1 (extended for Part 2)
// Codi Le Grange Slimowitz
//
// Full CRUD for Venues.
// URL map:
//   GET  /Venues              -> Index()            list all
//   GET  /Venues/Details/5    -> Details(5)         view one
//   GET  /Venues/Create       -> Create()           empty form
//   POST /Venues/Create       -> Create(venue)      save
//   GET  /Venues/Edit/5       -> Edit(5)            filled form
//   POST /Venues/Edit/5       -> Edit(5,venue)      save changes
//   GET  /Venues/Delete/5     -> Delete(5)          confirm page
//   POST /Venues/Delete/5     -> DeleteConfirmed(5) do the delete
//
// Part 2 changes:
//   - Inject IBlobService and use it on Create/Edit to upload image files.
//   - DeleteConfirmed now refuses to delete if the venue has bookings,
//     showing a clear toast back to the user instead of crashing.
//   - When a venue is deleted (no bookings), its blob image is also deleted.

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using EventEase.Services;

namespace EventEase.Controllers
{
    public class VenuesController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        private readonly IBlobService _blobs;

        public VenuesController(ApplicationDbContext ctx, IBlobService blobs)
        {
            _ctx = ctx;
            _blobs = blobs;
        }

        // GET: /Venues?search=cape
        // Optional search filters by venue name or location
        public async Task<IActionResult> Index(string? search)
        {
            var query = _ctx.Venues.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(v =>
                    v.Name.Contains(search) || v.Location.Contains(search));

            ViewBag.Search = search; // keeps the search term in the input on reload
            return View(await query.OrderBy(v => v.Name).ToListAsync());
        }

        // GET: /Venues/Details/5
        // ThenInclude lets me go one level deeper to load Event on each Booking
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _ctx.Venues
                .Include(v => v.Events)
                .Include(v => v.Bookings)
                    .ThenInclude(b => b.Event)
                .FirstOrDefaultAsync(v => v.VenueId == id);

            return venue == null ? NotFound() : View(venue);
        }

        // GET: /Venues/Create
        public IActionResult Create() => View();

        // POST: /Venues/Create
        // [ValidateAntiForgeryToken] prevents CSRF attacks
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Venue venue)
        {
            // ModelState checks all [Required], [Range] etc. annotations
            if (!ModelState.IsValid) return View(venue);

            // Part 2 — if the user picked a file, upload it to Azurite/Azure
            // and save the resulting URL on the venue record.
            // Wrapped in try/catch so a bad file doesn't crash the app —
            // the user just sees an inline validation error instead.
            if (venue.ImageFile != null)
            {
                try
                {
                    venue.ImageUrl = await _blobs.UploadAsync(venue.ImageFile);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(nameof(Venue.ImageFile), ex.Message);
                    return View(venue);
                }
            }

            _ctx.Add(venue);
            await _ctx.SaveChangesAsync();

            // TempData persists for one redirect - used to show the toast
            TempData["Toast"] = $"success|Venue \"{venue.Name}\" created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Venues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var venue = await _ctx.Venues.FindAsync(id);
            return venue == null ? NotFound() : View(venue);
        }

        // POST: /Venues/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Venue venue)
        {
            // Verify URL id matches the form id to prevent data tampering
            if (id != venue.VenueId) return NotFound();
            if (!ModelState.IsValid) return View(venue);

            // Part 2 — if a new file was uploaded, replace the old blob.
            // We grab the old URL first so we can delete it AFTER the new one
            // is safely saved (avoid orphan blobs if upload fails halfway).
            if (venue.ImageFile != null)
            {
                try
                {
                    var oldUrl = await _ctx.Venues
                        .Where(v => v.VenueId == id)
                        .Select(v => v.ImageUrl)
                        .FirstOrDefaultAsync();

                    venue.ImageUrl = await _blobs.UploadAsync(venue.ImageFile);
                    await _blobs.DeleteAsync(oldUrl); // best-effort cleanup
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(nameof(Venue.ImageFile), ex.Message);
                    return View(venue);
                }
            }

            try
            {
                _ctx.Update(venue);
                await _ctx.SaveChangesAsync();
                TempData["Toast"] = "success|Venue updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                // Venue was deleted by someone else between load and save
                if (!_ctx.Venues.Any(v => v.VenueId == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Venues/Delete/5
        // Load bookings so the view can warn if the venue has active bookings
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var venue = await _ctx.Venues
                .Include(v => v.Bookings)
                .FirstOrDefaultAsync(v => v.VenueId == id);
            return venue == null ? NotFound() : View(venue);
        }

        // POST: /Venues/Delete/5
        // [ActionName] needed because C# can't have two methods
        // with the same name and signature - this one handles POST
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _ctx.Venues
                .Include(v => v.Bookings)
                .FirstOrDefaultAsync(v => v.VenueId == id);

            if (venue == null) return RedirectToAction(nameof(Index));

            // Part 2 brief: "restrict the deletion of venues or events
            // associated with active bookings". The Restrict cascade rule
            // in the DbContext would throw a database exception; we check
            // up-front instead so we can show a friendly toast.
            if (venue.Bookings.Any())
            {
                TempData["Toast"] =
                    $"error|Cannot delete \"{venue.Name}\" — it has " +
                    $"{venue.Bookings.Count} active booking(s). " +
                    $"Cancel those bookings first.";
                return RedirectToAction(nameof(Index));
            }

            // Clean up the blob before removing the row so we don't orphan it.
            await _blobs.DeleteAsync(venue.ImageUrl);

            _ctx.Venues.Remove(venue);
            await _ctx.SaveChangesAsync();
            TempData["Toast"] = "success|Venue deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
