// EventEase - Controllers/BookingsController.cs
// CLDV6211 Cloud Development A - Part 1 (extended for Part 2 + Part 3)
// Codi Le Grange Slimowitz
//
// Full CRUD for Bookings.
// Bookings link to both a Venue and an Event so Create/Edit
// forms need two dropdowns. Search covers customer name,
// email, event, venue, and booking ID.
//
// Part 2 changes:
//   - Index projects into BookingsViewModel (consolidated booking view).
//   - Create/Edit prevent double-bookings (overlapping event date ranges).
// Part 3 changes:
//   - Index now accepts event type, date range, and availability filters.
//   - PopulateDropdowns shows the event type in the event dropdown text.

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using EventEase.ViewModels;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public BookingsController(ApplicationDbContext ctx) => _ctx = ctx;

        // GET: /Bookings?search=thabo&eventTypeId=1&fromDate=2025-09-01&toDate=2025-12-31&onlyAvailable=true
        //
        // Part 3 — multi-filter index.
        // Brief: "filter results by event type, date range, and venue availability."
        // All filters AND together, so any subset can be combined.
        public async Task<IActionResult> Index(
            string? search,
            int? eventTypeId,
            DateTime? fromDate,
            DateTime? toDate,
            bool onlyAvailable = false)
        {
            var query = _ctx.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                    .ThenInclude(e => e!.EventType)   // Part 3 — join through to type
                .AsQueryable();

            // ── Filter 1: free-text search (Part 2 behaviour, kept) ───────────
            if (!string.IsNullOrWhiteSpace(search))
            {
                int.TryParse(search, out int bookingIdSearch);

                query = query.Where(b =>
                    b.BookingId == bookingIdSearch                                 ||
                    (b.Event  != null && b.Event.Name.Contains(search))            ||
                    b.CustomerName.Contains(search)                                ||
                    b.CustomerEmail.Contains(search)                               ||
                    (b.Venue  != null && b.Venue.Name.Contains(search)));
            }

            // ── Filter 2: event type ──────────────────────────────────────────
            if (eventTypeId.HasValue && eventTypeId.Value > 0)
            {
                query = query.Where(b =>
                    b.Event != null && b.Event.EventTypeId == eventTypeId.Value);
            }

            // ── Filter 3: date range (on the linked Event's StartDate) ────────
            // "From" is inclusive of the start of that day.
            // "To" is inclusive of the END of that day, so we add one day.
            if (fromDate.HasValue)
            {
                var from = fromDate.Value.Date;
                query = query.Where(b => b.Event != null && b.Event.StartDate >= from);
            }
            if (toDate.HasValue)
            {
                var toEnd = toDate.Value.Date.AddDays(1);
                query = query.Where(b => b.Event != null && b.Event.StartDate < toEnd);
            }

            // ── Project to the consolidated ViewModel ─────────────────────────
            var rows = await query
                .OrderByDescending(b => b.BookingDate)
                .Select(b => new BookingsViewModel
                {
                    BookingId     = b.BookingId,
                    BookingDate   = b.BookingDate,
                    CustomerName  = b.CustomerName,
                    CustomerEmail = b.CustomerEmail,
                    CustomerPhone = b.CustomerPhone,

                    EventId       = b.EventId,
                    EventName     = b.Event != null ? b.Event.Name      : "",
                    EventStart    = b.Event != null ? b.Event.StartDate : DateTime.MinValue,
                    EventEnd      = b.Event != null ? b.Event.EndDate   : DateTime.MinValue,
                    EventImageUrl = b.Event != null ? b.Event.ImageUrl  : null,
                    EventTypeName = b.Event != null && b.Event.EventType != null
                                        ? b.Event.EventType.Name
                                        : "Unspecified",

                    VenueId       = b.VenueId,
                    VenueName     = b.Venue != null ? b.Venue.Name     : "",
                    VenueLocation = b.Venue != null ? b.Venue.Location : "",
                    VenueCapacity = b.Venue != null ? b.Venue.Capacity : 0,
                    VenueImageUrl = b.Venue != null ? b.Venue.ImageUrl : null
                })
                .ToListAsync();

            // ── Filter 4: venue availability ──────────────────────────────────
            // "Only show bookings at venues that are AVAILABLE in the chosen
            // range" — a venue is unavailable if any OTHER booking at the same
            // venue has an event overlapping the range. Re-uses the same overlap
            // rule as the double-booking validator. Done in memory (tiny dataset).
            if (onlyAvailable)
            {
                var rangeStart = fromDate?.Date ?? DateTime.Now.Date;
                var rangeEnd   = toDate?.Date.AddDays(1) ?? rangeStart.AddYears(5);

                var venueEventDates = await _ctx.Bookings
                    .Include(b => b.Event)
                    .AsNoTracking()
                    .Select(b => new {
                        b.VenueId,
                        b.BookingId,
                        Start = b.Event != null ? b.Event.StartDate : DateTime.MinValue,
                        End   = b.Event != null ? b.Event.EndDate   : DateTime.MinValue
                    })
                    .ToListAsync();

                rows = rows
                    .Where(r =>
                    {
                        var conflicting = venueEventDates.Any(x =>
                            x.VenueId == r.VenueId
                            && x.BookingId != r.BookingId
                            && x.Start < rangeEnd
                            && rangeStart < x.End);
                        return !conflicting;
                    })
                    .ToList();
            }

            // ── Sticky filter state back to the view ──────────────────────────
            ViewBag.Search        = search;
            ViewBag.EventTypeId   = eventTypeId;
            ViewBag.FromDate      = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate        = toDate?.ToString("yyyy-MM-dd");
            ViewBag.OnlyAvailable = onlyAvailable;

            ViewBag.EventTypes = new SelectList(
                await _ctx.EventTypes.OrderBy(t => t.Name).ToListAsync(),
                "EventTypeId", "Name", eventTypeId);

            return View(rows);
        }

        // GET: /Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _ctx.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                    .ThenInclude(e => e!.EventType)
                .FirstOrDefaultAsync(b => b.BookingId == id);
            return booking == null ? NotFound() : View(booking);
        }

        // GET: /Bookings/Create
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: /Bookings/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            await ValidateNoDoubleBookingAsync(booking, ignoreBookingId: 0);

            if (!ModelState.IsValid)
            {
                PopulateDropdowns(booking.VenueId, booking.EventId);
                return View(booking);
            }

            _ctx.Add(booking);
            await _ctx.SaveChangesAsync();
            TempData["Toast"] = $"success|Booking #{booking.BookingId} created for {booking.CustomerName}!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _ctx.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            PopulateDropdowns(booking.VenueId, booking.EventId);
            return View(booking);
        }

        // POST: /Bookings/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.BookingId) return NotFound();

            await ValidateNoDoubleBookingAsync(booking, ignoreBookingId: id);

            if (!ModelState.IsValid)
            {
                PopulateDropdowns(booking.VenueId, booking.EventId);
                return View(booking);
            }

            try
            {
                _ctx.Update(booking);
                await _ctx.SaveChangesAsync();
                TempData["Toast"] = "success|Booking updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_ctx.Bookings.Any(b => b.BookingId == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var booking = await _ctx.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.BookingId == id);
            return booking == null ? NotFound() : View(booking);
        }

        // POST: /Bookings/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _ctx.Bookings.FindAsync(id);
            if (booking != null)
            {
                _ctx.Bookings.Remove(booking);
                await _ctx.SaveChangesAsync();
                TempData["Toast"] = "success|Booking deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ── Part 2: Double-booking validation ─────────────────────────────────────
        // A venue is double-booked if there is already a booking at the SAME
        // venue whose linked event's date range OVERLAPS the date range of the
        // event we're trying to book. Two ranges overlap when
        // (StartA < EndB) AND (StartB < EndA).
        //
        // ignoreBookingId is used by Edit so the booking being edited isn't
        // counted as a clash with itself. Pass 0 from Create.
        private async Task ValidateNoDoubleBookingAsync(Booking booking, int ignoreBookingId)
        {
            var newEvent = await _ctx.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EventId == booking.EventId);

            if (newEvent == null)
            {
                ModelState.AddModelError(nameof(booking.EventId),
                    "The selected event no longer exists.");
                return;
            }

            var otherBookings = await _ctx.Bookings
                .AsNoTracking()
                .Where(b => b.VenueId == booking.VenueId
                         && b.BookingId != ignoreBookingId)
                .Include(b => b.Event)
                .ToListAsync();

            var clash = otherBookings.FirstOrDefault(b =>
                b.Event != null
                && b.Event.StartDate < newEvent.EndDate
                && newEvent.StartDate < b.Event.EndDate);

            if (clash != null)
            {
                ModelState.AddModelError(string.Empty,
                    $"Double booking detected: this venue is already booked for " +
                    $"\"{clash.Event!.Name}\" from " +
                    $"{clash.Event.StartDate:dd MMM yyyy HH:mm} to " +
                    $"{clash.Event.EndDate:dd MMM yyyy HH:mm} (Booking #{clash.BookingId}).");
            }
        }

        // Builds both Venue and Event dropdowns.
        // Part 3: events now show "EventName @ VenueName — Type".
        private void PopulateDropdowns(int venueId = 0, int eventId = 0)
        {
            ViewBag.Venues = new SelectList(
                _ctx.Venues.OrderBy(v => v.Name),
                "VenueId", "Name", venueId);

            ViewBag.Events = new SelectList(
                _ctx.Events
                    .Include(e => e.Venue)
                    .Include(e => e.EventType)
                    .OrderBy(e => e.Name)
                    .Select(e => new {
                        e.EventId,
                        DisplayName = e.Name
                            + " @ " + (e.Venue != null ? e.Venue.Name : "Unknown")
                            + (e.EventType != null ? " — " + e.EventType.Name : "")
                    }),
                "EventId", "DisplayName", eventId);
        }
    }
}