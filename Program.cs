using Bariwala.BLL;
using Bariwala.Guard;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options => options.Filters.Add<AppExceptionFilter>());
builder.Services.AddOpenApi();
builder.Services.AddBusinessLogic(builder.Configuration.GetConnectionString("DefaultConnection")!);

// Session is used to remember the logged in user
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Creates the database (if needed) and the first admin account
await app.Services.SetupDatabase();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSession();
app.MapControllers();

app.Run();
