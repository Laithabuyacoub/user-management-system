using Microsoft.AspNetCore.Connections;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Core;
using user_management_system.models;
using user_management_system.models.Repository;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDBContext>(options =>options.UseSqlServer(connectionString));
builder.Services.AddScoped<repositoy<User>, UserRepository>();
builder.Services.AddControllersWithViews();
var app = builder.Build();
/*if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}*/
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name:"default",
    pattern:"{controller=Home}/{action=Index}/{id?}"
    );

//app.MapGet("/", () => "Hello World!");

app.Run();
