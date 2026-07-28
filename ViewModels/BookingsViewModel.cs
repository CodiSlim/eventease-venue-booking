// EventEase - ViewModels/BookingsViewModel.cs
// CLDV6211 Cloud Development A - Part 2 (extended for Part 3)
// Codi Le Grange Slimowitz
//
// Flat shape that joins Booking + Event + Venue (+ EventType in Part 3)
// data into a single row for the consolidated bookings list.
//
// Why a ViewModel and not just the Booking entity?
//  - The Booking entity is a database entity. Pulling Venue/Event
//    fields up to the top level here makes the Razor view simpler
//    (@item.VenueName instead of @item.Venue?.Name) and avoids
//    nullable navigation property warnings.
//  - Keeps a clean separation between database shape and UI shape.

namespace EventEase.ViewModels
{
    public class BookingsViewModel
    {
        public int    BookingId    { get; set; }
        public DateTime BookingDate { get; set; }

        // Customer fields lifted from Booking
        public string CustomerName  { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }

        // Joined Event fields
        public int      EventId       { get; set; }
        public string   EventName     { get; set; } = string.Empty;
        public DateTime EventStart    { get; set; }
        public DateTime EventEnd      { get; set; }
        public string?  EventImageUrl { get; set; }

        // Part 3 — joined EventType name (or "Unspecified" when null)
        public string EventTypeName { get; set; } = "Unspecified";

        // Joined Venue fields
        public int     VenueId       { get; set; }
        public string  VenueName     { get; set; } = string.Empty;
        public string  VenueLocation { get; set; } = string.Empty;
        public int     VenueCapacity { get; set; }
        public string? VenueImageUrl { get; set; }
    }
}