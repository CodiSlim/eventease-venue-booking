// EventEase - Models/Booking.cs
// CLDV6211 Cloud Development A - Part 1
// Codi Le Grange Slimowitz
//
// Links a customer to a specific event at a specific venue.
// EF Core maps this to the [Bookings] table in SQL Server.

using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Booking
    {
        // PK - shown as #1, #2 etc. in the UI
        public int BookingId { get; set; }

        // Storing VenueId directly here (not just EventId) means I can
        // query "all bookings at this venue" without joining through Events
        [Required(ErrorMessage = "Please select a venue.")]
        [Display(Name = "Venue")]
        public int VenueId { get; set; }
        public Venue? Venue { get; set; }

        [Required(ErrorMessage = "Please select an event.")]
        [Display(Name = "Event")]
        public int EventId { get; set; }
        public Event? Event { get; set; }

        // Defaults to now so the form pre-fills with the current date/time
        [Required(ErrorMessage = "Please enter a booking date.")]
        [Display(Name = "Booking Date")]
        [DataType(DataType.DateTime)]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Please enter the customer's name.")]
        [StringLength(100)]
        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; } = string.Empty;

        // [EmailAddress] validates format like name@example.com
        [Required(ErrorMessage = "Please enter the customer's email.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Customer Email")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone Number")]
        public string? CustomerPhone { get; set; }

        // Max 500 chars - site.js shows a live counter for this field
        [StringLength(500)]
        public string? Notes { get; set; }
    }
}