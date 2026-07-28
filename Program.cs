// EventEase - Program.cs
// CLDV6211 Cloud Development A - Part 3
// Codi Le Grange Slimowitz

using EventEase.Data;
using EventEase.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Set up MVC and let me edit views without restarting the app
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();

// Connect to the database using the connection string.
// On my machine this is the Docker SQL Server, but on Azure the
// App Service connection string takes over so it uses Azure SQL instead.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register my BlobService so I can use it in the controllers.
// Only the connection string changes between Azurite and real Azure Storage.
builder.Services.AddScoped<IBlobService, BlobService>();

var app = builder.Build();

// Run any database migrations when the app starts.
// I wrapped this in a try/catch because on Azure, if the database is slow
// to respond, the app was timing out and not starting at all. The database
// is already set up, so if this fails the app can still run fine.
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Migration on startup failed, but the app will still start.");
    }
}

// Show a friendly error page when running live instead of the full error
if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Error");

app.UseStaticFiles(); // load my CSS, JS and images from wwwroot
app.UseRouting();
app.UseAuthorization();

// Default route, e.g. /Venues/Edit/5
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();