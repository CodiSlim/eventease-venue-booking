// EventEase - Controllers/HomeController.cs
// CLDV6211 Cloud Development A - Part 1
// Codi Le Grange Slimowitz
//
// Handles the dashboard homepage and the error page.

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using System.Diagnostics;

namespace EventEase.Controllers
{
    public class HomeController : Controller
    {
        // Injected by the DI container - registered in Program.cs
        private readonly ApplicationDbContext _ctx;

        public HomeController(ApplicationDbContext ctx) => _ctx = ctx;

        // GET: /
        // Loads counts and recent data for the dashboard stat cards and feeds
        public async Task<IActionResult> Index()
        {
            // Counts for the three stat cards
            ViewBag.VenueCount   = await _ctx.Venues.CountAsync();
            ViewBag.EventCount   = await _ctx.Events.CountAsync();
            ViewBag.BookingCount = await _ctx.Bookings.CountAsync();

            // Latest 5 bookings for the recent activity feed
            // .Include() eager-loads related Venue and Event so their names
            // are available in the view without extra queries
            ViewBag.RecentBookings = await _ctx.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                .OrderByDescending(b => b.BookingDate)
                .Take(5)
                .ToListAsync();

            // Next 4 upcoming events for the events feed
            ViewBag.UpcomingEvents = await _ctx.Events
                .Include(e => e.Venue)
                .Where(e => e.StartDate >= DateTime.Today)
                .OrderBy(e => e.StartDate)
                .Take(4)
                .ToListAsync();

            return View();
        }

        // GET: /Home/Error
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                // ?. null-conditional, ?? null-coalescing fallback
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}