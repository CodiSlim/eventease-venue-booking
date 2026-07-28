using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventEase.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Venues",
                columns: table => new
                {
                    VenueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venues", x => x.VenueId);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    EventId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VenueId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.EventId);
                    table.ForeignKey(
                        name: "FK_Events_Venues_VenueId",
                        column: x => x.VenueId,
                        principalTable: "Venues",
                        principalColumn: "VenueId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueId = table.Column<int>(type: "int", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_Bookings_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Venues_VenueId",
                        column: x => x.VenueId,
                        principalTable: "Venues",
                        principalColumn: "VenueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Venues",
                columns: new[] { "VenueId", "Capacity", "Description", "ImageUrl", "Location", "Name" },
                values: new object[,]
                {
                    { 1, 800, "A breathtaking Art Deco ballroom with crystal chandeliers and marble floors.", "https://images.unsplash.com/photo-1519167758481-83f550bb49b3?w=800&q=80", "Cape Town City Centre, Western Cape", "The Grand Ballroom" },
                    { 2, 200, "Open-air rooftop with 360-degree Johannesburg skyline views and retractable glass roof.", "https://images.unsplash.com/photo-1464366400600-7168b8af9bc3?w=800&q=80", "Sandton, Johannesburg, Gauteng", "Rooftop Pavilion" },
                    { 3, 350, "18th-century wine estate with barrel-vaulted cellars and mountain backdrop.", "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=800&q=80", "Stellenbosch, Western Cape", "Vineyard Estate" },
                    { 4, 300, "Converted warehouse with exposed brick, Edison bulb lighting, and raw steel features.", "https://images.unsplash.com/photo-1598488035139-bdbb2231ce04?w=800&q=80", "Woodstock, Cape Town, Western Cape", "The Industrial Loft" },
                    { 5, 600, "Modern glass conference centre with panoramic Indian Ocean views.", "https://images.unsplash.com/photo-1497366216548-37526070297c?w=800&q=80", "Umhlanga, Durban, KwaZulu-Natal", "Durban Beachfront Conference Centre" },
                    { 6, 250, "Restored 1920s colonial manor with indigenous gardens and oak-panelled hall.", "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=80", "Hatfield, Pretoria, Gauteng", "Pretoria Heritage Manor" },
                    { 7, 120, "Sustainable eco-venue in indigenous Outeniqua forest with open-air amphitheatre.", "https://images.unsplash.com/photo-1441974231531-c6227db76b6e?w=800&q=80", "Wilderness, George, Western Cape", "Garden Route Eco Retreat" },
                    { 8, 1200, "Johannesburg's largest indoor arena with 2400sqm main floor and VIP sky boxes.", "https://images.unsplash.com/photo-1540039155733-5bb30b4f5e62?w=800&q=80", "Rosebank, Johannesburg, Gauteng", "Rosebank Skyline Arena" },
                    { 9, 450, "Glass pavilion with unobstructed Table Mountain and harbour views.", "https://images.unsplash.com/photo-1495576775051-8af0d10f19b1?w=800&q=80", "V&A Waterfront, Cape Town, Western Cape", "V&A Waterfront Pavilion" },
                    { 10, 80, "Exclusive game reserve lodge with boma fire pit and private game drives.", "https://images.unsplash.com/photo-1535941339077-2dd1c7963098?w=800&q=80", "Hoedspruit, Limpopo", "Bushveld Safari Lodge" }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "Description", "EndDate", "ImageUrl", "Name", "StartDate", "VenueId" },
                values: new object[,]
                {
                    { 1, "Two-day tech conference for South Africa's top innovators and developers.", new DateTime(2025, 9, 13, 18, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&q=80", "Cape Town Tech Summit 2025", new DateTime(2025, 9, 12, 9, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, "Black-tie evening celebrating Cape Winelands produce with sommelier-guided tastings.", new DateTime(2025, 10, 4, 23, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1510812431401-41d2bd2722f3?w=800&q=80", "Stellenbosch Wine & Dine Gala", new DateTime(2025, 10, 4, 18, 30, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 3, "Product unveiling for NovaDrive's electric vehicle lineup with live demos.", new DateTime(2025, 11, 20, 16, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1593941707882-a5bba14938c7?w=800&q=80", "NovaDrive EV Product Launch", new DateTime(2025, 11, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 4, "Africa's largest fintech conference covering mobile payments and blockchain.", new DateTime(2025, 8, 8, 17, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1559136555-9303baea8ebd?w=800&q=80", "AfricaFinTech Forum 2025", new DateTime(2025, 8, 7, 8, 30, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 5, "Annual black-tie heritage celebration with live orchestra and period decor.", new DateTime(2025, 9, 24, 23, 59, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1516450360452-9312f5e86fc7?w=800&q=80", "Pretoria Heritage Ball", new DateTime(2025, 9, 24, 19, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 6, "Three-day corporate wellness retreat with forest bathing and mindfulness sessions.", new DateTime(2025, 10, 19, 12, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1506126613408-eca07ce68773?w=800&q=80", "Garden Route Wellness Retreat", new DateTime(2025, 10, 17, 14, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 7, "20 artists across three stages with food markets and art installations.", new DateTime(2025, 12, 6, 2, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?w=800&q=80", "Afrobeats Music Festival", new DateTime(2025, 12, 5, 16, 0, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 8, "30 designers showcasing collections, live streamed to 50 countries.", new DateTime(2025, 7, 25, 20, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=800&q=80", "Cape Town Fashion Week 2025", new DateTime(2025, 7, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), 9 },
                    { 9, "Three-day C-suite leadership retreat combining game drives and strategy sessions.", new DateTime(2025, 8, 17, 11, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1516426122078-c23e76319801?w=800&q=80", "Executive Safari Leadership Forum", new DateTime(2025, 8, 14, 15, 0, 0, 0, DateTimeKind.Unspecified), 10 },
                    { 10, "Three days of design thinking workshops and product showcases.", new DateTime(2025, 11, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1492538368677-f6e0afe31dcc?w=800&q=80", "Joburg Design & Innovation Expo", new DateTime(2025, 11, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 11, "KZN's largest entrepreneurship conference for township businesses and youth.", new DateTime(2025, 9, 5, 17, 30, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1552664730-d307ca884978?w=800&q=80", "Durban Entrepreneurs Summit", new DateTime(2025, 9, 5, 8, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 12, "Five-course dinner with harbour fireworks countdown and after-party.", new DateTime(2026, 1, 1, 4, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1467810563316-b5476525c0f9?w=800&q=80", "New Year's Eve Gala 2025", new DateTime(2025, 12, 31, 19, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 13, "Post-race celebration for 3000 runners with wine tasting and live music.", new DateTime(2025, 10, 12, 22, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1530549387789-4c1017266635?w=800&q=80", "Cape Winelands Marathon After-Party", new DateTime(2025, 10, 12, 14, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 14, "Annual Gauteng business excellence awards across 20 industry categories.", new DateTime(2025, 11, 14, 23, 30, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1531058020387-3be344556be6?w=800&q=80", "Sandton Corporate Awards Dinner", new DateTime(2025, 11, 14, 18, 30, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 15, "Monthly pitch competition with R500,000 in investment prizes available.", new DateTime(2025, 8, 28, 21, 0, 0, 0, DateTimeKind.Unspecified), "https://images.unsplash.com/photo-1559136555-9303baea8ebd?w=800&q=80", "SA Startup Pitch Night", new DateTime(2025, 8, 28, 17, 30, 0, 0, DateTimeKind.Unspecified), 4 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "BookingId", "BookingDate", "CustomerEmail", "CustomerName", "CustomerPhone", "EventId", "Notes", "VenueId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "thabo.nkosi@techsummit.co.za", "Thabo Nkosi", "+27 82 555 0101", 1, "VIP setup required. Front row for 10 delegates. AV team at 07:00.", 1 },
                    { 2, new DateTime(2025, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "amelia@capegalas.co.za", "Amelia van der Berg", "+27 83 444 0202", 2, "Kosher meals for 12 guests. Table plan due 2 weeks prior.", 3 },
                    { 3, new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "sipho.dlamini@africafintech.com", "Sipho Dlamini", "+27 71 333 0303", 4, "Translation booths and hybrid streaming required.", 5 },
                    { 4, new DateTime(2025, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "nomvula@afrobeats.co.za", "Nomvula Khumalo", "+27 79 222 0404", 7, "Three-stage setup. Security briefing on 01 Dec.", 8 },
                    { 5, new DateTime(2025, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "brendan.olivier@execretreats.co.za", "Brendan Olivier", "+27 82 111 0505", 9, "15 delegates. Dietary requirements submitted.", 10 },
                    { 6, new DateTime(2025, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "zanele@ctfashionweek.co.za", "Zanele Mokoena", "+27 61 777 0606", 8, "Runway 15m x 3m. Backstage access from 06:00.", 9 },
                    { 7, new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "pieter@capetownevents.co.za", "Pieter Groenewald", "+27 84 999 0707", 12, "700 guests. Fireworks permit obtained. Bar closes 02:00.", 1 },
                    { 8, new DateTime(2025, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "fatima.essop@heritagesa.org", "Fatima Essop", "+27 72 888 0808", 5, "1910s period decor. Orchestra 9-piece. Halaal catering.", 6 },
                    { 9, new DateTime(2025, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "keegan.petersen@novadrive.co.za", "Keegan Petersen", "+27 83 666 0909", 3, "3 EV units via loading bay night before. Media wall at entrance.", 4 },
                    { 10, new DateTime(2025, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "thandeka@sandtonawards.co.za", "Thandeka Mthembu", "+27 76 555 1010", 14, "180 guests. Podium and trophy display. Photographer confirmed.", 2 },
                    { 11, new DateTime(2025, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "ruan.botha@wellnesscorp.co.za", "Ruan Botha", "+27 82 444 1111", 6, "40 delegates, 3 nights. Vegan meals. Yoga at 06:30 daily.", 7 },
                    { 12, new DateTime(2025, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "ayanda.zulu@kwazulubiz.co.za", "Ayanda Zulu", "+27 71 333 1212", 11, "500 delegates. Transport from Umlazi. Streaming to 3 provinces.", 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_EventId",
                table: "Bookings",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_VenueId",
                table: "Bookings",
                column: "VenueId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_VenueId",
                table: "Events",
                column: "VenueId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "Venues");
        }
    }
}
