using ANDtr.Data;
using ANDtr.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();   // turn on MVC (controllers + Razor views)

// ---- Database ----
// Read "Data Source=andtr.db" from appsettings.json and make the file path absolute
// (relative to the project folder), so it's the same file however the app is started.
var sqlite = new SqliteConnectionStringBuilder(builder.Configuration.GetConnectionString("DefaultConnection"));
sqlite.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqlite.DataSource);
builder.Services.AddDbContext<DatabaseContext>(options => options.UseSqlite(sqlite.ToString()));

// ---- Accounts (ASP.NET Core Identity) ----
builder.Services
    .AddIdentity<AppUser, IdentityRole>(options =>
    {
        // Sign Up takes "Email or Username", so a username without an email is allowed
        options.User.RequireUniqueEmail = false;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;   // relax the defaults a little
        // 5 wrong passwords in a row locks the account for 5 minutes (slows down password guessing)
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<DatabaseContext>()           // store users/roles in our database
    .AddDefaultTokenProviders();

// Where to send people who aren't logged in / aren't allowed
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login";
    options.AccessDeniedPath = "/Login/AccessDenied";   // logged in, but the wrong role
});

var app = builder.Build();

// ---- Create / update the database and fill it on startup ----
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        db.Database.Migrate();   // creates andtr.db if missing and applies any new migrations

        var xlsxPath = Path.Combine(app.Environment.ContentRootPath, "Data", "FDAdataset.xlsx");
        if (File.Exists(xlsxPath))
        {
            DbSeeder.Seed(db, xlsxPath);
        }
        else
        {
            // Not fatal: the app still runs, there just won't be any notices to search
            logger.LogWarning("Spreadsheet not found at {Path} - the notices table will stay empty.", xlsxPath);
        }

        await IdentitySeeder.SeedAsync(scope.ServiceProvider, app.Configuration);
    }
    catch (Exception ex)
    {
        // The app can't work without its database, so log a clear reason and stop
        logger.LogCritical(ex, "Couldn't set up the database. Check the connection string in appsettings.json " +
                               "and that the app can write to {Folder}.", app.Environment.ContentRootPath);
        throw;
    }
}

// ---- Error pages ----
if (!app.Environment.IsDevelopment())
{
    // In Development you get the detailed error page instead, which is more useful while coding
    app.UseExceptionHandler("/Home/Error");                           // unexpected crash -> friendly page
}
app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");   // 404 etc. -> same page

app.MapStaticAssets();          // serve files from wwwroot (css, images, js)
app.UseAuthentication();        // read the login cookie: who is this?
app.UseAuthorization();         // check [Authorize]: are they allowed?
app.MapControllerRoute(         // URL /{controller}/{action}/{id} -> Controller method
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
