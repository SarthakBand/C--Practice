var builder = WebApplication.CreateBuilder(args);

// Addd services to the container.
builder.Services.AddControllersWithViews();
//builder.Services.AddExceptionHandler<>();
builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler("/Error/Handle");

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();