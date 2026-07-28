// EventEase - Data/ApplicationDbContext.cs
// CLDV6211 Cloud Development A - Part 1 (extended for Part 3)
// Codi Le Grange Slimowitz
//
// The EF Core database context - the bridge between C# and SQL Server.
// All database queries go through this class.
//
// References:
// Microsoft (2024). EF Core DbContext. https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
// Microsoft (2024). EF Core Data Seeding. https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding

using Microsoft.EntityFrameworkCore;
using EventEase.Models;

namespace EventEase.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Options (connection string etc.) are injected from Program.cs via DI
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Each DbSet maps to a table - also the entry point for LINQ queries
        public DbSet<Venue>      Venues      { get; set; }
        public DbSet<Event>      Events      { get; set; }
        public DbSet<Booking>    Bookings    { get; set; }
        public DbSet<EventType>  EventTypes  { get; set; } // Part 3 - lookup table

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fix: SQL Server error 1785 - multiple cascade paths
            // Booking has FK to both Venue and Event, so deleting a Venue
            // would cascade to Events AND directly to Bookings - two paths.
            // Setting both to Restrict means bookings must be deleted first.
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Venue)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VenueId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Event)
                .WithMany(e => e.Bookings)
                .HasForeignKey(b => b.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data - inserted during migration if it doesn't exist.
            // IDs must be hardcoded for EF Core seeding to work correctly.
            // I used South African venues, events, and customer names
            // to keep the data realistic and locally relevant.

            // Part 3 - seed the EventType lookup with 8 predefined categories.
            // Hardcoded IDs so they stay stable across migrations and can be
            // referenced by Event.EventTypeId in the event seed data below.
            modelBuilder.Entity<EventType>().HasData(
                new EventType { EventTypeId = 1, Name = "Conference",
                    Description = "Professional gatherings, summits, and expos." },
                new EventType { EventTypeId = 2, Name = "Wedding",
                    Description = "Ceremonies and receptions." },
                new EventType { EventTypeId = 3, Name = "Concert",
                    Description = "Live music performances." },
                new EventType { EventTypeId = 4, Name = "Corporate",
                    Description = "Company functions, product launches, AGMs." },
                new EventType { EventTypeId = 5, Name = "Gala",
                    Description = "Formal black-tie dinners and awards evenings." },
                new EventType { EventTypeId = 6, Name = "Festival",
                    Description = "Multi-day cultural, music, or food events." },
                new EventType { EventTypeId = 7, Name = "Workshop",
                    Description = "Training sessions, masterclasses, retreats." },
                new EventType { EventTypeId = 8, Name = "Sports",
                    Description = "Tournaments, races, sporting awards." }
            );

            modelBuilder.Entity<Venue>().HasData(
                new Venue { VenueId=1, Name="The Grand Ballroom", Location="Cape Town City Centre, Western Cape", Capacity=800,
                    Description="A breathtaking Art Deco ballroom with crystal chandeliers and marble floors.",
                    ImageUrl="https://images.unsplash.com/photo-1519167758481-83f550bb49b3?w=800&q=80" },
                new Venue { VenueId=2, Name="Rooftop Pavilion", Location="Sandton, Johannesburg, Gauteng", Capacity=200,
                    Description="Open-air rooftop with 360-degree Johannesburg skyline views and retractable glass roof.",
                    ImageUrl="https://images.unsplash.com/photo-1464366400600-7168b8af9bc3?w=800&q=80" },
                new Venue { VenueId=3, Name="Vineyard Estate", Location="Stellenbosch, Western Cape", Capacity=350,
                    Description="18th-century wine estate with barrel-vaulted cellars and mountain backdrop.",
                    ImageUrl="https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=800&q=80" },
                new Venue { VenueId=4, Name="The Industrial Loft", Location="Woodstock, Cape Town, Western Cape", Capacity=300,
                    Description="Converted warehouse with exposed brick, Edison bulb lighting, and raw steel features.",
                    ImageUrl="https://images.unsplash.com/photo-1598488035139-bdbb2231ce04?w=800&q=80" },
                new Venue { VenueId=5, Name="Durban Beachfront Conference Centre", Location="Umhlanga, Durban, KwaZulu-Natal", Capacity=600,
                    Description="Modern glass conference centre with panoramic Indian Ocean views.",
                    ImageUrl="https://images.unsplash.com/photo-1497366216548-37526070297c?w=800&q=80" },
                new Venue { VenueId=6, Name="Pretoria Heritage Manor", Location="Hatfield, Pretoria, Gauteng", Capacity=250,
                    Description="Restored 1920s colonial manor with indigenous gardens and oak-panelled hall.",
                    ImageUrl="https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=80" },
                new Venue { VenueId=7, Name="Garden Route Eco Retreat", Location="Wilderness, George, Western Cape", Capacity=120,
                    Description="Sustainable eco-venue in indigenous Outeniqua forest with open-air amphitheatre.",
                    ImageUrl="https://images.unsplash.com/photo-1441974231531-c6227db76b6e?w=800&q=80" },
                new Venue { VenueId=8, Name="Rosebank Skyline Arena", Location="Rosebank, Johannesburg, Gauteng", Capacity=1200,
                    Description="Johannesburg's largest indoor arena with 2400sqm main floor and VIP sky boxes.",
                    ImageUrl="https://images.unsplash.com/photo-1540039155733-5bb30b4f5e62?w=800&q=80" },
                new Venue { VenueId=9, Name="V&A Waterfront Pavilion", Location="V&A Waterfront, Cape Town, Western Cape", Capacity=450,
                    Description="Glass pavilion with unobstructed Table Mountain and harbour views.",
                    ImageUrl="https://images.unsplash.com/photo-1495576775051-8af0d10f19b1?w=800&q=80" },
                new Venue { VenueId=10, Name="Bushveld Safari Lodge", Location="Hoedspruit, Limpopo", Capacity=80,
                    Description="Exclusive game reserve lodge with boma fire pit and private game drives.",
                    ImageUrl="https://images.unsplash.com/photo-1535941339077-2dd1c7963098?w=800&q=80" }
            );

            modelBuilder.Entity<Event>().HasData(
                new Event { EventId=1, Name="Cape Town Tech Summit 2025",
                    Description="Two-day tech conference for South Africa's top innovators and developers.",
                    StartDate=new DateTime(2025,9,12,9,0,0), EndDate=new DateTime(2025,9,13,18,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&q=80", VenueId=1, EventTypeId=1 },
                new Event { EventId=2, Name="Stellenbosch Wine & Dine Gala",
                    Description="Black-tie evening celebrating Cape Winelands produce with sommelier-guided tastings.",
                    StartDate=new DateTime(2025,10,4,18,30,0), EndDate=new DateTime(2025,10,4,23,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1510812431401-41d2bd2722f3?w=800&q=80", VenueId=3, EventTypeId=5 },
                new Event { EventId=3, Name="NovaDrive EV Product Launch",
                    Description="Product unveiling for NovaDrive's electric vehicle lineup with live demos.",
                    StartDate=new DateTime(2025,11,20,10,0,0), EndDate=new DateTime(2025,11,20,16,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1593941707882-a5bba14938c7?w=800&q=80", VenueId=4, EventTypeId=4 },
                new Event { EventId=4, Name="AfricaFinTech Forum 2025",
                    Description="Africa's largest fintech conference covering mobile payments and blockchain.",
                    StartDate=new DateTime(2025,8,7,8,30,0), EndDate=new DateTime(2025,8,8,17,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1559136555-9303baea8ebd?w=800&q=80", VenueId=5, EventTypeId=1 },
                new Event { EventId=5, Name="Pretoria Heritage Ball",
                    Description="Annual black-tie heritage celebration with live orchestra and period decor.",
                    StartDate=new DateTime(2025,9,24,19,0,0), EndDate=new DateTime(2025,9,24,23,59,0),
                    ImageUrl="https://images.unsplash.com/photo-1516450360452-9312f5e86fc7?w=800&q=80", VenueId=6, EventTypeId=5 },
                new Event { EventId=6, Name="Garden Route Wellness Retreat",
                    Description="Three-day corporate wellness retreat with forest bathing and mindfulness sessions.",
                    StartDate=new DateTime(2025,10,17,14,0,0), EndDate=new DateTime(2025,10,19,12,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1506126613408-eca07ce68773?w=800&q=80", VenueId=7, EventTypeId=7 },
                new Event { EventId=7, Name="Afrobeats Music Festival",
                    Description="20 artists across three stages with food markets and art installations.",
                    StartDate=new DateTime(2025,12,5,16,0,0), EndDate=new DateTime(2025,12,6,2,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?w=800&q=80", VenueId=8, EventTypeId=6 },
                new Event { EventId=8, Name="Cape Town Fashion Week 2025",
                    Description="30 designers showcasing collections, live streamed to 50 countries.",
                    StartDate=new DateTime(2025,7,22,10,0,0), EndDate=new DateTime(2025,7,25,20,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=800&q=80", VenueId=9, EventTypeId=6 },
                new Event { EventId=9, Name="Executive Safari Leadership Forum",
                    Description="Three-day C-suite leadership retreat combining game drives and strategy sessions.",
                    StartDate=new DateTime(2025,8,14,15,0,0), EndDate=new DateTime(2025,8,17,11,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1516426122078-c23e76319801?w=800&q=80", VenueId=10, EventTypeId=7 },
                new Event { EventId=10, Name="Joburg Design & Innovation Expo",
                    Description="Three days of design thinking workshops and product showcases.",
                    StartDate=new DateTime(2025,11,5,9,0,0), EndDate=new DateTime(2025,11,7,18,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1492538368677-f6e0afe31dcc?w=800&q=80", VenueId=8, EventTypeId=1 },
                new Event { EventId=11, Name="Durban Entrepreneurs Summit",
                    Description="KZN's largest entrepreneurship conference for township businesses and youth.",
                    StartDate=new DateTime(2025,9,5,8,0,0), EndDate=new DateTime(2025,9,5,17,30,0),
                    ImageUrl="https://images.unsplash.com/photo-1552664730-d307ca884978?w=800&q=80", VenueId=5, EventTypeId=1 },
                new Event { EventId=12, Name="New Year's Eve Gala 2025",
                    Description="Five-course dinner with harbour fireworks countdown and after-party.",
                    StartDate=new DateTime(2025,12,31,19,0,0), EndDate=new DateTime(2026,1,1,4,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1467810563316-b5476525c0f9?w=800&q=80", VenueId=1, EventTypeId=5 },
                new Event { EventId=13, Name="Cape Winelands Marathon After-Party",
                    Description="Post-race celebration for 3000 runners with wine tasting and live music.",
                    StartDate=new DateTime(2025,10,12,14,0,0), EndDate=new DateTime(2025,10,12,22,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1530549387789-4c1017266635?w=800&q=80", VenueId=3, EventTypeId=8 },
                new Event { EventId=14, Name="Sandton Corporate Awards Dinner",
                    Description="Annual Gauteng business excellence awards across 20 industry categories.",
                    StartDate=new DateTime(2025,11,14,18,30,0), EndDate=new DateTime(2025,11,14,23,30,0),
                    ImageUrl="https://images.unsplash.com/photo-1531058020387-3be344556be6?w=800&q=80", VenueId=2, EventTypeId=4 },
                new Event { EventId=15, Name="SA Startup Pitch Night",
                    Description="Monthly pitch competition with R500,000 in investment prizes available.",
                    StartDate=new DateTime(2025,8,28,17,30,0), EndDate=new DateTime(2025,8,28,21,0,0),
                    ImageUrl="https://images.unsplash.com/photo-1559136555-9303baea8ebd?w=800&q=80", VenueId=4, EventTypeId=4 }
            );

            modelBuilder.Entity<Booking>().HasData(
                new Booking { BookingId=1, VenueId=1, EventId=1, BookingDate=new DateTime(2025,9,12),
                    CustomerName="Thabo Nkosi", CustomerEmail="thabo.nkosi@techsummit.co.za",
                    CustomerPhone="+27 82 555 0101", Notes="VIP setup required. Front row for 10 delegates. AV team at 07:00." },
                new Booking { BookingId=2, VenueId=3, EventId=2, BookingDate=new DateTime(2025,10,4),
                    CustomerName="Amelia van der Berg", CustomerEmail="amelia@capegalas.co.za",
                    CustomerPhone="+27 83 444 0202", Notes="Kosher meals for 12 guests. Table plan due 2 weeks prior." },
                new Booking { BookingId=3, VenueId=5, EventId=4, BookingDate=new DateTime(2025,8,7),
                    CustomerName="Sipho Dlamini", CustomerEmail="sipho.dlamini@africafintech.com",
                    CustomerPhone="+27 71 333 0303", Notes="Translation booths and hybrid streaming required." },
                new Booking { BookingId=4, VenueId=8, EventId=7, BookingDate=new DateTime(2025,12,5),
                    CustomerName="Nomvula Khumalo", CustomerEmail="nomvula@afrobeats.co.za",
                    CustomerPhone="+27 79 222 0404", Notes="Three-stage setup. Security briefing on 01 Dec." },
                new Booking { BookingId=5, VenueId=10, EventId=9, BookingDate=new DateTime(2025,8,14),
                    CustomerName="Brendan Olivier", CustomerEmail="brendan.olivier@execretreats.co.za",
                    CustomerPhone="+27 82 111 0505", Notes="15 delegates. Dietary requirements submitted." },
                new Booking { BookingId=6, VenueId=9, EventId=8, BookingDate=new DateTime(2025,7,22),
                    CustomerName="Zanele Mokoena", CustomerEmail="zanele@ctfashionweek.co.za",
                    CustomerPhone="+27 61 777 0606", Notes="Runway 15m x 3m. Backstage access from 06:00." },
                new Booking { BookingId=7, VenueId=1, EventId=12, BookingDate=new DateTime(2025,12,31),
                    CustomerName="Pieter Groenewald", CustomerEmail="pieter@capetownevents.co.za",
                    CustomerPhone="+27 84 999 0707", Notes="700 guests. Fireworks permit obtained. Bar closes 02:00." },
                new Booking { BookingId=8, VenueId=6, EventId=5, BookingDate=new DateTime(2025,9,24),
                    CustomerName="Fatima Essop", CustomerEmail="fatima.essop@heritagesa.org",
                    CustomerPhone="+27 72 888 0808", Notes="1910s period decor. Orchestra 9-piece. Halaal catering." },
                new Booking { BookingId=9, VenueId=4, EventId=3, BookingDate=new DateTime(2025,11,20),
                    CustomerName="Keegan Petersen", CustomerEmail="keegan.petersen@novadrive.co.za",
                    CustomerPhone="+27 83 666 0909", Notes="3 EV units via loading bay night before. Media wall at entrance." },
                new Booking { BookingId=10, VenueId=2, EventId=14, BookingDate=new DateTime(2025,11,14),
                    CustomerName="Thandeka Mthembu", CustomerEmail="thandeka@sandtonawards.co.za",
                    CustomerPhone="+27 76 555 1010", Notes="180 guests. Podium and trophy display. Photographer confirmed." },
                new Booking { BookingId=11, VenueId=7, EventId=6, BookingDate=new DateTime(2025,10,17),
                    CustomerName="Ruan Botha", CustomerEmail="ruan.botha@wellnesscorp.co.za",
                    CustomerPhone="+27 82 444 1111", Notes="40 delegates, 3 nights. Vegan meals. Yoga at 06:30 daily." },
                new Booking { BookingId=12, VenueId=5, EventId=11, BookingDate=new DateTime(2025,9,5),
                    CustomerName="Ayanda Zulu", CustomerEmail="ayanda.zulu@kwazulubiz.co.za",
                    CustomerPhone="+27 71 333 1212", Notes="500 delegates. Transport from Umlazi. Streaming to 3 provinces." }
            );
        }
    }
}