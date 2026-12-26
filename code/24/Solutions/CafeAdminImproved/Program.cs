using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<CafeAdmin.Data.CafeContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Cafe")));

var app = builder.Build();

// Create or update the database, and add three sample items if it's empty (Chapter 24).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CafeAdmin.Data.CafeContext>();
    await db.Database.MigrateAsync();
    if (!await db.MenuItems.AnyAsync())
    {
        db.MenuItems.AddRange(
            new() { Name = "Tea", Category = "Drink", PriceCents = 180 },
            new() { Name = "Coffee", Category = "Drink", PriceCents = 220 },
            new() { Name = "Lemon tart", Category = "Cake", PriceCents = 375 });
        await db.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
