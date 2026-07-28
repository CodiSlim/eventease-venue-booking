// EventEase - Models/Event.cs
// CLDV6211 Cloud Development A - Part 1 (extended for Part 2)
// Codi Le Grange Slimowitz
//
// Represents an event scheduled at a venue.
// EF Core maps this to the [Events] table in SQL Server.
//
// Part 2 changes:
//   - Removed [Url] attribute on ImageUrl (now populated by BlobService).
//   - Added [NotMapped] IFormFile? ImageFile for the upload form.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Event
    {
        // PK - auto-incremented
        public int EventId { get; set; }

        [Required(ErrorMessage = "Please enter an event name.")]
        [StringLength(150, MinimumLength = 2)]
        [Display(Name = "Event Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        // [DataType.DateTime] tells Razor to render a datetime-local picker
        [Required(ErrorMessage = "Please set a start date and time.")]
        [Display(Name = "Start Date")]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        // EndDate > StartDate is validated in the controller
        // because data annotations can't compare two fields directly
        [Required(ErrorMessage = "Please set an end date and time.")]
        [Display(Name = "End Date")]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        // Azurite/Azure blob URL — populated by BlobService.
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        // Part 2 — uploaded file. [NotMapped] keeps it out of the database.
        [NotMapped]
        [Display(Name = "Upload Image")]
        public IFormFile? ImageFile { get; set; }

        // FK to Venue - every event must belong to a venue
        [Required(ErrorMessage = "Please select a venue.")]
        [Display(Name = "Venue")]
        public int VenueId { get; set; }

        // Navigation property - populated by .Include(e => e.Venue) in queries
        public Venue? Venue { get; set; }
        
        // ── Part 3 - Event Type lookup ────────────────────────────────────────
        // Nullable (int?) on purpose so the migration doesn't fail on existing
        // seeded events that don't have a type yet. The Create/Edit forms let
        // the user pick a type, and "Unspecified" is shown when this is null.
        [Display(Name = "Event Type")]
        public int? EventTypeId { get; set; }
        public EventType? EventType { get; set; }
        
        
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
