// EventEase - Models/Venue.cs
// CLDV6211 Cloud Development A - Part 1 (extended for Part 2)
// Codi Le Grange Slimowitz
//
// Represents a physical venue that can host events.
// EF Core maps this class to the [Venues] table in SQL Server (Code-First).
//
// Part 2 changes:
//   - Removed the [Url] attribute on ImageUrl because in Part 2 the URL
//     is always populated by BlobService after a successful upload, so
//     we no longer let users paste arbitrary URLs.
//   - Added [NotMapped] IFormFile? ImageFile so the upload form binds
//     to a file picker. It's NotMapped so EF Core doesn't try to create
//     a column for it in SQL Server.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Venue
    {
        // PK - EF Core auto-increments this (IDENTITY column)
        public int VenueId { get; set; }

        [Required(ErrorMessage = "Please enter a venue name.")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Venue Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a location.")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a capacity.")]
        [Range(1, 100000, ErrorMessage = "Capacity must be between 1 and 100,000.")]
        public int Capacity { get; set; }

        // Optional - ? makes it nullable so the DB column allows NULLs
        [StringLength(1000)]
        public string? Description { get; set; }

        // Stored Azure/Azurite blob URL — populated by BlobService.UploadAsync
        // after a file has been uploaded. Left as plain string (no [Url] attribute)
        // because Azurite blob URIs use 127.0.0.1 which some validators flag.
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        // Part 2 — file upload field. [NotMapped] tells EF Core to ignore
        // this property when generating the database schema. The user picks
        // a file in the browser, the controller hands it to BlobService,
        // and the resulting blob URL is saved into ImageUrl above.
        [NotMapped]
        [Display(Name = "Upload Image")]
        public IFormFile? ImageFile { get; set; }

        // Navigation properties - EF Core uses these for JOINs with .Include()
        public ICollection<Event> Events { get; set; } = new List<Event>();

        // Direct FK to Booking so I can query "all bookings at this venue"
        // without joining through Events every time
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
