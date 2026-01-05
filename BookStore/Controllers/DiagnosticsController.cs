using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class DiagnosticsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public DiagnosticsController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var diagnostics = new System.Text.StringBuilder();

            diagnostics.AppendLine("<h1>BookStore Diagnostics</h1>");
            diagnostics.AppendLine("<h3>Database Status</h3>");

            // Check database
            try
            {
                var canConnect = await _context.Database.CanConnectAsync();
                diagnostics.AppendLine($"Database connected: {canConnect}<br/>");

                if (canConnect)
                {
                    var usersCount = await _userManager.Users.CountAsync();
                    var rolesCount = await _roleManager.Roles.CountAsync();
                    diagnostics.AppendLine($"Total users: {usersCount}<br/>");
                    diagnostics.AppendLine($"Total roles: {rolesCount}<br/>");
                }
            }
            catch (Exception ex)
            {
                diagnostics.AppendLine($"Database error: {ex.Message}<br/>");
            }

            diagnostics.AppendLine("<h3>admin User Check</h3>");

            // Check admin user
            var adminUser = await _userManager.FindByEmailAsync("admin@bookstore.com");
            if (adminUser == null)
            {
                diagnostics.AppendLine("❌ admin user (admin@bookstore.com) NOT FOUND<br/>");
            }
            else
            {
                diagnostics.AppendLine($"✅ admin user found: {adminUser.Email}<br/>");

                // Check roles
                var roles = await _userManager.GetRolesAsync(adminUser);
                diagnostics.AppendLine($"User roles: {string.Join(", ", roles)}<br/>");

                if (!roles.Contains("admin"))
                {
                    diagnostics.AppendLine("❌ User is NOT in 'admin' role<br/>");
                    diagnostics.AppendLine("<a href='/Diagnostics/FixAdminRole'>Click here to fix admin role</a><br/>");
                }
                else
                {
                    diagnostics.AppendLine("✅ User IS in 'admin' role<br/>");
                }
            }

            diagnostics.AppendLine("<h3>All Users</h3>");
            var allUsers = await _userManager.Users.ToListAsync();
            foreach (var user in allUsers)
            {
                var userRoles = await _userManager.GetRolesAsync(user);
                diagnostics.AppendLine($"{user.Email} - Roles: {string.Join(", ", userRoles)}<br/>");
            }

            diagnostics.AppendLine("<h3>All Roles</h3>");
            var allRoles = await _roleManager.Roles.ToListAsync();
            foreach (var role in allRoles)
            {
                diagnostics.AppendLine($"{role.Name}<br/>");
            }

            diagnostics.AppendLine("<hr/><h3>Current User Info</h3>");
            if (User.Identity.IsAuthenticated)
            {
                diagnostics.AppendLine($"Current user: {User.Identity.Name}<br/>");
                diagnostics.AppendLine($"Is authenticated: {User.Identity.IsAuthenticated}<br/>");
                diagnostics.AppendLine($"Is in admin role: {User.IsInRole("admin")}<br/>");
            }
            else
            {
                diagnostics.AppendLine("Not logged in<br/>");
            }

            return Content(diagnostics.ToString(), "text/html");
        }

        public async Task<IActionResult> FixAdminRole()
        {
            // Ensure admin role exists
            if (!await _roleManager.RoleExistsAsync("admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("admin"));
            }

            // Get or create admin user
            var adminUser = await _userManager.FindByEmailAsync("admin@bookstore.com");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin@bookstore.com",
                    Email = "admin@bookstore.com",
                    FullName = "Administrator",
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(adminUser, "Admin@123");
                if (!result.Succeeded)
                {
                    return Content($"Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }

            // Add to admin role
            if (!await _userManager.IsInRoleAsync(adminUser, "admin"))
            {
                await _userManager.AddToRoleAsync(adminUser, "admin");
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> CreateTestUser()
        {
            var testUser = new ApplicationUser
            {
                UserName = "test@bookstore.com",
                Email = "test@bookstore.com",
                FullName = "Test User",
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(testUser, "Test@123");
            if (result.Succeeded)
            {
                return Content("Test user created: test@bookstore.com / Test@123");
            }

            return Content($"Failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }
}