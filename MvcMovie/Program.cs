using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MvcMovie.Models.FredHireABoatContext>(options =>
{
    var connectionString =
        Environment.GetEnvironmentVariable("MYSQL_CONNECTION_STRING")
        ?? builder.Configuration.GetConnectionString("FredHireABoat");

    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException(
            "Configure MYSQL_CONNECTION_STRING or ConnectionStrings:FredHireABoat in user-secrets.");
    }

    options.UseMySql(
        connectionString,
        ServerVersion.Parse("10.4.32-mariadb"),
        mysqlOptions => mysqlOptions.EnableRetryOnFailure());
});

var app = builder.Build();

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
