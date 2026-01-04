using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Configure DbContext
builder.Services.AddDbContext<AlumniDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlServerOptions => sqlServerOptions
            .EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null)
            .CommandTimeout(120)
    ));

// Configure Identity
builder.Services.AddIdentity<User, Role>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false; // Set to true in production
})
.AddEntityFrameworkStores<AlumniDbContext>()
.AddDefaultTokenProviders();

// Configure cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
});

// Add session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add HTTP Context Accessor
builder.Services.AddHttpContextAccessor();

// Add distributed memory cache (for session)
builder.Services.AddDistributedMemoryCache();

var app = builder.Build();

// Initialize database and seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AlumniDbContext>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        var roleManager = services.GetRequiredService<RoleManager<Role>>();

        // Ensure database is created
        context.Database.EnsureCreated();

        // Seed roles if they don't exist
        await SeedRoles(roleManager);

        // Seed default admin user
        await SeedAdminUser(userManager, context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// =============================================
// Seed Methods
// =============================================

static async Task SeedRoles(RoleManager<Role> roleManager)
{
    string[] roleNames = { "SuperAdmin", "InstitutionAdmin", "Alumni", "Student" };

    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var role = new Role
            {
                Name = roleName,
                NormalizedName = roleName.ToUpper(),
                Description = $"{roleName} role"
            };
            await roleManager.CreateAsync(role);
        }
    }
}

static async Task SeedAdminUser(UserManager<User> userManager, AlumniDbContext context)
{
    var adminEmail = "admin@alumni.com";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        // Create a default institution if none exists
        var institution = context.Institutions.FirstOrDefault();
        if (institution == null)
        {
            // Get or create subscription plan
            var plan = context.SubscriptionPlans.FirstOrDefault();
            if (plan == null)
            {
                plan = new SubscriptionPlan
                {
                    PlanName = "Free",
                    PlanCode = "FREE",
                    MonthlyPrice = 0,
                    YearlyPrice = 0,
                    MaxAlumni = 100,
                    MaxStudents = 50,
                    MaxAdmins = 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                context.SubscriptionPlans.Add(plan);
                await context.SaveChangesAsync();
            }

            institution = new Institution
            {
                InstitutionName = "Demo University",
                InstitutionCode = "DEMO-001",
                InstitutionType = "University",
                Email = "info@demo.edu.bd",
                Phone = "+880 1XXX-XXXXXX",
                Address = "Dhaka, Bangladesh",
                City = "Dhaka",
                District = "Dhaka",
                Division = "Dhaka",
                Country = "Bangladesh",
                IsActive = true,
                SubscriptionPlanId = plan.PlanId,
                SubscriptionStartDate = DateTime.UtcNow,
                SubscriptionEndDate = DateTime.UtcNow.AddYears(1),
                CreatedAt = DateTime.UtcNow
            };
            context.Institutions.Add(institution);
            await context.SaveChangesAsync();
        }

        // Create admin user
        adminUser = new User
        {
            UserName = adminEmail,
            Email = adminEmail,
            NormalizedUserName = adminEmail.ToUpper(),
            NormalizedEmail = adminEmail.ToUpper(),
            EmailConfirmed = true,
            PhoneNumber = "+880 1XXX-XXXXXX",
            PhoneNumberConfirmed = true,
            InstitutionId = institution.InstitutionId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(adminUser, "Admin@123");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "InstitutionAdmin");
        }
    }
}