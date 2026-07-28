// EventEase - Models/EventType.cs
// CLDV6211 Cloud Development A - Part 3
// Codi Le Grange Slimowitz
//
// Lookup table for classifying events (Conference, Wedding, Concert, etc.).
// The brief requires this as a "lookup table" rather than a hardcoded enum -
// the difference matters because rows in a lookup table can be added or
// removed at runtime without redeploying, and they can be referenced by a
// foreign key from the Event model.
//
// EF Core maps this class to the [EventTypes] table in SQL Server.

using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class EventType
    {
        // Primary key - auto-incremented by the database
        public int EventTypeId { get; set; }

        [Required(ErrorMessage = "Please enter an event type name.")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Event Type")]
        public string Name { get; set; } = string.Empty;

        // Short hint shown in dropdowns and admin pages. Optional.
        [StringLength(250)]
        public string? Description { get; set; }

        // Inverse navigation - lets us query "all events of this type".
        // EF Core uses this to understand the one-to-many relationship.
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}