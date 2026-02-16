using Ketering.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<CateringContext>(options =>
    options.UseSqlite("Data Source=ketering.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CateringContext>();
    DbInitializer.Seed(context);
}



app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();

app.Run();
