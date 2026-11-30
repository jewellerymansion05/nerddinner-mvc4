using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using NerdDinner.Models;

var builder = WebApplication.CreateBuilder(args);

var dataDirectory = builder.Environment.ContentRootPath;
var connectionString = builder.Configuration.GetConnectionString("NerdDinner") ?? $"Data Source={Path.Combine(dataDirectory, "nerddinner.db")}";
builder.Services.AddDbContext<NerdDinnerContext>(options => options.UseSqlite(connectionString));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/LogOff";
    });
builder.Services.AddAuthorization();
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NerdDinnerContext>();
    db.Database.EnsureCreated();
    if (!db.Dinners.Any())
    {
        db.Dinners.Add(new Dinner
        {
            DinnerID = 1,
            Title = "Welcome to Nerd Dinner",
            EventDate = DateTime.Now.AddDays(7),
            Description = "A modernized .NET 8 Nerd Dinner.",
            HostedBy = "Demo",
            ContactPhone = "555-0100",
            Address = "Seattle, WA",
            Country = "USA",
            Latitude = 47.6062,
            Longitude = -122.3321
        });
        db.SaveChanges();
    }
}

app.Run();
