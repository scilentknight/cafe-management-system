using CafeManager.Web.Authorization;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ──────────────────────────────────────────────
// Database
// ──────────────────────────────────────────────
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ──────────────────────────────────────────────
// Identity
// ──────────────────────────────────────────────
// IMPORTANT:
// We use ApplicationUser + ApplicationRole,
// not IdentityUser + IdentityRole.
builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>(options =>
    {
        // Password policy
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredLength = 6;

        // Lockout
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(5);

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.AllowedForNewUsers = true;

        // User
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// ──────────────────────────────────────────────
// Cookie / Authentication
// ──────────────────────────────────────────────
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Home/Login";
    options.LogoutPath = "/Home/Logout";
    options.AccessDeniedPath = "/Home/AccessDenied";

    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;

    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy =
        CookieSecurePolicy.SameAsRequest;

    options.Cookie.Name = "CafeManager.Auth";
});

// ──────────────────────────────────────────────
// MVC
// ──────────────────────────────────────────────
builder.Services.AddControllersWithViews(options =>
{
    // Centralized audit logging for every state-changing action, instead of
    // duplicating log calls across every controller.
    options.Filters.Add<CafeManager.Web.Filters.AuditLogActionFilter>();
});

// Allow AJAX (fetch/$.ajax) POSTs, e.g. the POS screen, to carry the
// anti-forgery token as a request header instead of a form field.
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");

// ──────────────────────────────────────────────
// Application Services
// ──────────────────────────────────────────────

builder.Services.AddScoped<
    IDashboardService,
    DashboardService>();

builder.Services.AddScoped<
    IUserService,
    UserService>();

builder.Services.AddScoped<
    IRoleService,
    RoleService>();

// Permission service
builder.Services.AddScoped<
    IPermissionService,
    PermissionService>();

// ──────────────────────────────────────────────
// Dynamic, database-driven RBAC (permission-based authorization)
// ──────────────────────────────────────────────
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IPermissionCache, PermissionCache>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddAuthorization();

builder.Services.AddScoped<
    ICategoryService,
    CategoryService>();

builder.Services.AddScoped<
    IProductService,
    ProductService>();

builder.Services.AddScoped<
    ICustomerService,
    CustomerService>();

builder.Services.AddScoped<
    ITableService,
    TableService>();

builder.Services.AddScoped<
    IReservationService,
    ReservationService>();

builder.Services.AddScoped<
    IOrderService,
    OrderService>();

builder.Services.AddScoped<
    IInventoryService,
    InventoryService>();

builder.Services.AddScoped<
    IKitchenService,
    KitchenService>();

builder.Services.AddScoped<
    ISupplierService,
    SupplierService>();

builder.Services.AddScoped<
    IEmployeeService,
    EmployeeService>();

builder.Services.AddScoped<
    IAttendanceService,
    AttendanceService>();

builder.Services.AddScoped<
    IExpenseService,
    ExpenseService>();

builder.Services.AddScoped<
    INotificationService,
    NotificationService>();

builder.Services.AddScoped<
    IFeedbackService,
    FeedbackService>();

builder.Services.AddScoped<
    ICouponService,
    CouponService>();

builder.Services.AddScoped<
    ISettingService,
    SettingService>();

builder.Services.AddScoped<
    IAuditLogService,
    AuditLogService>();

builder.Services.AddScoped<
    ISalesService,
    SalesService>();

// ──────────────────────────────────────────────
// AutoMapper
// ──────────────────────────────────────────────
builder.Services.AddAutoMapper(typeof(Program).Assembly);

var app = builder.Build();

// ──────────────────────────────────────────────
// Middleware Pipeline
// ──────────────────────────────────────────────

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

// ──────────────────────────────────────────────
// MVC Routing
// ──────────────────────────────────────────────

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// ──────────────────────────────────────────────
// Database Migration & Seeding
// ──────────────────────────────────────────────

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var context =
            services.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        await DbSeeder.SeedAsync(services);
    }
    catch (Exception ex)
    {
        var logger =
            services.GetRequiredService<ILogger<Program>>();

        logger.LogError(
            ex,
            "An error occurred while migrating/seeding the database."
        );
    }
}

app.Run();