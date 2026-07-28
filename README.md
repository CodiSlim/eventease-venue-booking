# EventEase, Venue and Event Booking System

A full stack ASP.NET Core MVC application for managing venues, events, and bookings,
backed by SQL Server through Entity Framework Core and deployed to Azure App Service with
image uploads to Azure Blob Storage.

Built for a Cloud Development module across three parts: local database first, then blob
storage, then cloud deployment.

## What it does

- **Full CRUD across four entities:** Venues, Events, Event Types, and Bookings, each with
  its own controller and set of Razor views.
- **Relational integrity.** A booking links a customer to a specific event at a specific
  venue. Venues and events cannot be deleted while bookings reference them, and the UI
  explains why rather than throwing a foreign key error at the user.
- **Double booking prevention.** The bookings controller rejects a second booking for the
  same venue and time slot before it reaches the database.
- **Image uploads.** Venues and events accept an image, uploaded through a `BlobService`
  to Azure Blob Storage, or to Azurite when running locally.
- **Search and filtering.** Bookings can be filtered by event type, date range, and
  availability, and searched by booking ID or event name.
- **Server and client side validation** through data annotations, with validation
  summaries rendered in every form.

## How to run it

```bash
git clone https://github.com/CodiSlim/eventease-venue-booking.git
cd eventease-venue-booking
cp appsettings.Development.json.example appsettings.Development.json
# edit the connection string in that file
dotnet ef database update
dotnet run
```

Requires .NET 8, SQL Server (or SQL Server in Docker), and Azurite for local blob storage.

**Configuration is never committed.** `appsettings.Development.json` is gitignored and an
example file is provided in its place. For anything beyond local development, use
`dotnet user-secrets` or App Service application settings.

## Architecture

```
Controllers/   Venues, Events, EventTypes, Bookings, Home
Models/        Entities with data annotation validation
ViewModels/    BookingsViewModel, flattens booking + event + venue for the list view
Data/          ApplicationDbContext, relationships, cascade rules, seed data
Migrations/    EF Core migrations, InitialCreate and AddEventType
Services/      BlobService behind IBlobService, registered in the DI container
Views/         20+ Razor views across five controllers plus shared layout
```

Around 5,500 lines across 45 source files.

**Design decisions worth noting:**

- `BlobService` sits behind an `IBlobService` interface and is registered in the DI
  container, so the controllers depend on the abstraction rather than the Azure SDK. The
  same code path serves local Azurite and live Azure Storage, and only the connection
  string changes between them.
- `Booking` stores `VenueId` directly rather than reaching it through `Event`, which makes
  "all bookings at this venue" a single query instead of a join.
- Startup runs `Database.Migrate()` inside a try/catch, so a cold Azure container that
  cannot reach SQL immediately fails gracefully instead of timing out the whole app.

## Built with

C#, .NET 8, ASP.NET Core MVC, Entity Framework Core, SQL Server, Azure SQL Database,
Azure Blob Storage, Azure App Service, Razor, JavaScript

## What I learned

The deployment taught me more than the code did. The app worked locally and then failed on
Azure because the container timed out running migrations against a database that had not
finished waking up. Wrapping the migration and letting the app start anyway was the fix,
and it was the first time I had to think about the difference between "works on my
machine" and "works when the machine is somewhere else and slower".

The delete restriction was the other one. My first version let you delete a venue and then
crashed on the bookings page with a foreign key error. Blocking the delete and explaining
why in the UI is a much smaller amount of code than handling the error afterwards.

## What I would do differently

- **No authentication.** Anyone who can reach the app can edit any booking. Identity would
  be the first addition.
- **Controllers are doing business logic** that belongs in a service layer, particularly
  the double booking check.
- **No automated tests.** The double booking rule is pure logic and is the obvious first
  unit test.
