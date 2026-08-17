using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Constants;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;

namespace CafeManager.Web.Data;

/// <summary>
/// Seeds initial roles, users, permissions, role-permission grants, and
/// application settings on startup. All authorization is enforced through
/// the seeded Permission/RolePermission rows (see Authorization/), not
/// through the role names themselves — an administrator can rename these
/// roles, deactivate them, or create entirely new roles with different
/// permission sets from the admin panel without touching code.
/// </summary>
public static class DbSeeder
{
    private static readonly (string Name, string Module, string Description)[] PermissionCatalog =
    {
        ("Dashboard.View", "Dashboard", "View the dashboard"),

        ("Users.View", "Users", "View users"),
        ("Users.Create", "Users", "Create users"),
        ("Users.Edit", "Users", "Edit users, including assigning roles and toggling status"),
        ("Users.Delete", "Users", "Delete users"),

        ("Roles.View", "Roles", "View roles"),
        ("Roles.Create", "Roles", "Create roles"),
        ("Roles.Edit", "Roles", "Edit roles, including assigning permissions"),
        ("Roles.Delete", "Roles", "Delete roles"),

        ("Permissions.View", "Permissions", "View permissions"),
        ("Permissions.Create", "Permissions", "Create permissions"),
        ("Permissions.Edit", "Permissions", "Edit permissions"),
        ("Permissions.Delete", "Permissions", "Delete permissions"),

        ("Categories.View", "Categories", "View categories"),
        ("Categories.Create", "Categories", "Create categories"),
        ("Categories.Edit", "Categories", "Edit categories"),
        ("Categories.Delete", "Categories", "Delete categories"),

        ("Products.View", "Products", "View products"),
        ("Products.Create", "Products", "Create products"),
        ("Products.Edit", "Products", "Edit products"),
        ("Products.Delete", "Products", "Delete products"),

        ("Tables.View", "Tables", "View cafe tables"),
        ("Tables.Create", "Tables", "Create cafe tables"),
        ("Tables.Edit", "Tables", "Edit cafe tables"),
        ("Tables.Delete", "Tables", "Delete cafe tables"),

        ("Orders.View", "Orders", "View orders"),
        ("Orders.Edit", "Orders", "Edit orders"),

        ("Pos.Access", "Pos", "Access the point-of-sale screen"),
        ("Pos.Submit", "Pos", "Submit orders from the point-of-sale screen"),

        ("Kitchen.View", "Kitchen", "View the kitchen display"),
        ("Kitchen.Edit", "Kitchen", "Update kitchen order status"),

        ("Reservations.View", "Reservations", "View reservations"),
        ("Reservations.Create", "Reservations", "Create reservations"),
        ("Reservations.Edit", "Reservations", "Edit reservations"),
        ("Reservations.Delete", "Reservations", "Delete reservations"),

        ("Customers.View", "Customers", "View customers"),
        ("Customers.Create", "Customers", "Create customers"),
        ("Customers.Edit", "Customers", "Edit customers"),
        ("Customers.Delete", "Customers", "Delete customers"),

        ("Inventory.View", "Inventory", "View inventory items"),
        ("Inventory.Create", "Inventory", "Create inventory items"),
        ("Inventory.Edit", "Inventory", "Edit inventory items"),
        ("Inventory.Delete", "Inventory", "Delete inventory items"),

        ("Suppliers.View", "Suppliers", "View suppliers"),
        ("Suppliers.Create", "Suppliers", "Create suppliers"),
        ("Suppliers.Edit", "Suppliers", "Edit suppliers"),
        ("Suppliers.Delete", "Suppliers", "Delete suppliers"),

        ("Employees.View", "Employees", "View employees"),
        ("Employees.Create", "Employees", "Create employees"),
        ("Employees.Edit", "Employees", "Edit employees"),
        ("Employees.Delete", "Employees", "Delete employees"),

        ("Attendance.View", "Attendance", "View attendance records"),
        ("Attendance.Create", "Attendance", "Record attendance"),

        ("Expenses.View", "Expenses", "View expenses"),
        ("Expenses.Create", "Expenses", "Create expenses"),
        ("Expenses.Edit", "Expenses", "Edit expenses"),
        ("Expenses.Delete", "Expenses", "Delete expenses"),

        ("Notifications.View", "Notifications", "View and manage your own notifications"),

        ("Feedback.View", "Feedback", "View feedback"),
        ("Feedback.Create", "Feedback", "Create feedback"),
        ("Feedback.Edit", "Feedback", "Edit feedback"),
        ("Feedback.Delete", "Feedback", "Delete feedback"),

        ("Coupons.View", "Coupons", "View coupons"),
        ("Coupons.Create", "Coupons", "Create coupons"),
        ("Coupons.Edit", "Coupons", "Edit coupons"),
        ("Coupons.Delete", "Coupons", "Delete coupons"),

        ("Settings.View", "Settings", "View system settings"),
        ("Settings.Edit", "Settings", "Edit system settings"),

        ("AuditLogs.View", "AuditLogs", "View audit logs"),

        ("Sales.View", "Sales", "View sales summaries"),
        ("Analytics.View", "Analytics", "View analytics"),
        ("Reports.View", "Reports", "View reports"),

        ("Profile.View", "Profile", "View your own profile"),
        ("Profile.Edit", "Profile", "Edit your own profile and password"),
    };

    private static string[] Crud(string module) => new[]
    {
        $"{module}.View", $"{module}.Create", $"{module}.Edit", $"{module}.Delete"
    };

    private static readonly string[] EveryoneGets =
    {
        "Dashboard.View", "Profile.View", "Profile.Edit", "Notifications.View"
    };

    /// <summary>
    /// Default permission grants per seeded role, chosen to reproduce
    /// exactly the access each role had under the old
    /// [Authorize(Roles = "...")] attributes prior to the RBAC migration.
    /// </summary>
    private static Dictionary<string, string[]> GetDefaultRoleGrants()
    {
        var allPermissionNames = PermissionCatalog.Select(p => p.Name).ToArray();

        var admin = Crud("Users")
            .Concat(Crud("Permissions"))
            .Concat(Crud("Categories"))
            .Concat(Crud("Products"))
            .Concat(Crud("Tables"))
            .Concat(new[] { "Orders.View", "Orders.Edit" })
            .Concat(new[] { "Pos.Access", "Pos.Submit" })
            .Concat(new[] { "Kitchen.View", "Kitchen.Edit" })
            .Concat(Crud("Reservations"))
            .Concat(Crud("Customers"))
            .Concat(Crud("Inventory"))
            .Concat(Crud("Suppliers"))
            .Concat(Crud("Employees"))
            .Concat(new[] { "Attendance.View", "Attendance.Create" })
            .Concat(Crud("Expenses"))
            .Concat(Crud("Feedback"))
            .Concat(Crud("Coupons"))
            .Concat(new[] { "AuditLogs.View" })
            .Concat(new[] { "Sales.View", "Analytics.View", "Reports.View" })
            .Concat(EveryoneGets)
            .Distinct()
            .ToArray();

        var manager = Crud("Categories")
            .Concat(Crud("Customers"))
            .Concat(Crud("Inventory"))
            .Concat(new[] { "Kitchen.View", "Kitchen.Edit" })
            .Concat(new[] { "Orders.View", "Orders.Edit" })
            .Concat(new[] { "Pos.Access", "Pos.Submit" })
            .Concat(Crud("Products"))
            .Concat(Crud("Reservations"))
            .Concat(Crud("Suppliers"))
            .Concat(Crud("Tables"))
            .Concat(new[] { "Attendance.View", "Attendance.Create" })
            .Concat(Crud("Feedback"))
            .Concat(new[] { "Sales.View", "Analytics.View", "Reports.View" })
            .Concat(EveryoneGets)
            .Distinct()
            .ToArray();

        var staff = Crud("Customers")
            .Concat(new[] { "Kitchen.View", "Kitchen.Edit" })
            .Concat(new[] { "Orders.View", "Orders.Edit" })
            .Concat(new[] { "Pos.Access", "Pos.Submit" })
            .Concat(Crud("Reservations"))
            .Concat(Crud("Tables"))
            .Concat(EveryoneGets)
            .Distinct()
            .ToArray();

        return new Dictionary<string, string[]>
        {
            [Roles.SuperAdmin] = allPermissionNames,
            [Roles.Admin] = admin,
            [Roles.Manager] = manager,
            [Roles.Staff] = staff,
        };
    }

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        // Use ApplicationRole (not IdentityRole) to match the registered Identity configuration
        var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        // ── Roles ──────────────────────────────────────
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = role, IsActive = true });
            }
        }

        // ── Permissions (idempotent) ────────────────────
        var existingPermissionNames = await context.Permissions
            .IgnoreQueryFilters()
            .Select(p => p.Name)
            .ToListAsync();

        var missingPermissions = PermissionCatalog
            .Where(p => !existingPermissionNames.Contains(p.Name))
            .Select(p => new Permission
            {
                Name = p.Name,
                Module = p.Module,
                Description = p.Description,
                IsActive = true
            })
            .ToList();

        if (missingPermissions.Count > 0)
        {
            context.Permissions.AddRange(missingPermissions);
            await context.SaveChangesAsync();
        }

        // ── Default role -> permission grants (only for roles with no grants yet) ──
        var permissionsByName = await context.Permissions
            .ToDictionaryAsync(p => p.Name, p => p.Id);

        var roleGrants = GetDefaultRoleGrants();

        foreach (var (roleName, permissionNames) in roleGrants)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null) continue;

            var hasAnyGrant = await context.RolePermissions.AnyAsync(rp => rp.RoleId == role.Id);
            if (hasAnyGrant) continue;

            foreach (var permissionName in permissionNames)
            {
                if (!permissionsByName.TryGetValue(permissionName, out var permissionId)) continue;

                context.RolePermissions.Add(new RolePermission
                {
                    RoleId = role.Id,
                    PermissionId = permissionId
                });
            }
        }

        await context.SaveChangesAsync();

        // ── SuperAdmin user ────────────────────────────
        var superAdminEmail = "admin@cafemanager.com";
        var superAdmin = await userManager.FindByEmailAsync(superAdminEmail);
        if (superAdmin == null)
        {
            superAdmin = new ApplicationUser
            {
                UserName = "superadmin",
                Email = superAdminEmail,
                FirstName = "Super",
                LastName = "Admin",
                EmailConfirmed = true,
                PhoneNumber = "+1234567890",
                IsActive = true
            };
            var result = await userManager.CreateAsync(superAdmin, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(superAdmin, Roles.SuperAdmin);
        }

        // ── Admin user ─────────────────────────────────
        var adminEmail = "manager@cafemanager.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = "admin",
                Email = adminEmail,
                FirstName = "John",
                LastName = "Admin",
                EmailConfirmed = true,
                PhoneNumber = "+1234567891",
                IsActive = true
            };
            var result = await userManager.CreateAsync(admin, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, Roles.Admin);
        }

        // ── Manager user ───────────────────────────────
        var mgrEmail = "mgr@cafemanager.com";
        var mgr = await userManager.FindByEmailAsync(mgrEmail);
        if (mgr == null)
        {
            mgr = new ApplicationUser
            {
                UserName = "manager",
                Email = mgrEmail,
                FirstName = "Sarah",
                LastName = "Manager",
                EmailConfirmed = true,
                IsActive = true
            };
            var result = await userManager.CreateAsync(mgr, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(mgr, Roles.Manager);
        }

        // ── Staff user ─────────────────────────────────
        var staffEmail = "staff@cafemanager.com";
        var staff = await userManager.FindByEmailAsync(staffEmail);
        if (staff == null)
        {
            staff = new ApplicationUser
            {
                UserName = "staff",
                Email = staffEmail,
                FirstName = "Alex",
                LastName = "Staff",
                EmailConfirmed = true,
                IsActive = true
            };
            var result = await userManager.CreateAsync(staff, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(staff, Roles.Staff);
        }

        // ── Default Settings ───────────────────────────
        if (!await context.Settings.AnyAsync())
        {
            context.Settings.AddRange(
                new Setting { Key = "CafeName",          Value = "CaféManager",           Group = "General",   Description = "The name of the cafe displayed throughout the system." },
                new Setting { Key = "CafeAddress",       Value = "123 Coffee Street",      Group = "General",   Description = "Physical address of the cafe." },
                new Setting { Key = "CafePhone",         Value = "+1 (555) 000-0000",      Group = "General",   Description = "Contact phone number." },
                new Setting { Key = "CafeEmail",         Value = "hello@cafemanager.com",  Group = "General",   Description = "Contact email address." },
                new Setting { Key = "Currency",          Value = "$",                      Group = "Finance",   Description = "Currency symbol shown on receipts and reports." },
                new Setting { Key = "TaxRate",           Value = "0.08",                   Group = "Finance",   Description = "Default tax rate applied to orders (e.g. 0.08 = 8%)." },
                new Setting { Key = "LowStockThreshold", Value = "10",                     Group = "Inventory", Description = "Alert threshold for low stock inventory items." },
                new Setting { Key = "ReservationLeadTimeMinutes", Value = "30",            Group = "Operations",Description = "Minimum lead time in minutes required for a reservation." },
                new Setting { Key = "OpeningTime",       Value = "07:00",                  Group = "Operations",Description = "Cafe opening time (24-hour format)." },
                new Setting { Key = "ClosingTime",       Value = "22:00",                  Group = "Operations",Description = "Cafe closing time (24-hour format)." }
            );
            await context.SaveChangesAsync();
        }
    }
}
