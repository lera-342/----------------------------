using DAL;
using BLL;
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("pgs")
   ?? throw new InvalidOperationException("Connection string not found.");
//string connectionString = builder.Configuration.GetConnectionString("MongoConnection")
//    ?? throw new InvalidOperationException("Connection string not found.");
// Add services to the container.
builder.Services.AddDB(connectionString);   
//builder.Services.AddMongoDB(connectionString);
builder.Services.AddBLLServices();
builder.Services.AddControllersWithViews();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
