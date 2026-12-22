using Bariwala.API.Auth;
using Bariwala.API.Middleware;
using Bariwala.BLL.Mapping;
using Bariwala.BLL.Services;
using Bariwala.DAL;
using Bariwala.DAL.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- DAL: DbContext and repositories ----------
builder.Services.AddDbContext<BariwalaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BariwalaDb")));

// Generic repository: one line serves every entity (Module 14)
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
// Entity-specific repositories with search and paging
builder.Services.AddScoped<IMaintenanceRequestRepository, MaintenanceRequestRepository>();
builder.Services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();
builder.Services.AddScoped<ITransactionManager, TransactionManager>();

// ---------- BLL: services and AutoMapper ----------
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<FlatService>();
builder.Services.AddScoped<BillService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<VendorService>();
builder.Services.AddScoped<ExpenseService>();
builder.Services.AddScoped<FamilyMemberService>();
builder.Services.AddScoped<ProfileUpdateRequestService>();
builder.Services.AddScoped<MaintenanceRequestService>();
builder.Services.AddScoped<WorkOrderService>();

// AutoMapper 15+ uses the configuration lambda (Module 9, slide 15)
builder.Services.AddAutoMapper(cfg =>
{
    cfg.LicenseKey = builder.Configuration["AutoMapper:LicenseKey"];
    cfg.AddProfile<MappingProfile>();
});

// ---------- Session (Module 8) ----------
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.Name = "Bariwala.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ---------- Cookie authentication (Module 10) ----------
builder.Services.AddAuthentication(AuthConstants.Scheme)
    .AddCookie(AuthConstants.Scheme, options =>
    {
        options.Cookie.Name = AuthConstants.CookieName;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        // Always in production (HTTPS only); SameAsRequest lets Postman test over http://localhost
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;

        // This is an API: answer 401/403 instead of redirecting to a login page
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

// ---------- API ----------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Bariwala API", Version = "v1",
        Description = "Rental property management API. Log in with POST /api/auth/login; the browser keeps the cookie." });
});

var app = builder.Build();

// Apply pending migrations at startup (same as running "dotnet ef database update")
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<BariwalaDbContext>().Database.Migrate();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

// Order matters: routing -> session -> authentication -> authorization -> endpoints
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
