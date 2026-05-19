var builder = WebApplication.CreateBuilder(args);

// MVC services add karta hai
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// wwwroot ke static files allow karta hai
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default route: direct Feedback/Create open hoga
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Feedback}/{action=Create}/{id?}");

app.Run();