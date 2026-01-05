using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Create roles
            string[] roleNames = { "Admin", "User" };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create default admin user
            
            var adminEmail = "admin@bookstore.com";
            var adminPassword = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Administrator",
                    EmailConfirmed = true
                };

                var createAdmin = await userManager.CreateAsync(adminUser, adminPassword);
                if (createAdmin.Succeeded)
                {
                    // Make sure to add to BOTH Admin role
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    Console.WriteLine("admin user created and added to admin role.");
                }
                else
                {
                    Console.WriteLine($"Failed to create admin: {string.Join(", ", createAdmin.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                // Check if already in Admin role
                var isInAdminRole = await userManager.IsInRoleAsync(adminUser, "Admin");
                if (!isInAdminRole)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    Console.WriteLine("Added existing admin user to Admin role.");
                }
            }

            // Create sample data if database is empty
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            if (!context.Authors.Any())
            {
                var authors = new List<AuthorModel>
                {
                    new AuthorModel { FullName = "Stephen King", Nationality = "American", IsActive = true },
                    new AuthorModel { FullName = "J.K. Rowling", Nationality = "British", IsActive = true },
                    new AuthorModel { FullName = "George Orwell", Nationality = "British", IsActive = true }
                };
                context.Authors.AddRange(authors);
                await context.SaveChangesAsync();
            }

            if (!context.Publishers.Any())
            {
                var publishers = new List<PublisherModel>
                {
                    new PublisherModel { Name = "Penguin Random House", City = "New York", Country = "USA", IsActive = true },
                    new PublisherModel { Name = "HarperCollins", City = "London", Country = "UK", IsActive = true },
                    new PublisherModel { Name = "Simon & Schuster", City = "New York", Country = "USA", IsActive = true }
                };
                context.Publishers.AddRange(publishers);
                await context.SaveChangesAsync();
            }

            if (!context.BookModels.Any())
            {
                var author = await context.Authors.FirstOrDefaultAsync();
                var publisher = await context.Publishers.FirstOrDefaultAsync();

                if (author != null && publisher != null)
                {
                    var books = new List<BookModel>
                    {
                        new BookModel
                        {
                            Title = "The Shining",
                            AuthorId = author.Id,
                            PublisherId = publisher.Id,
                            Genre = Genre.Romance,
                            Price = 19.99m,
                            PublishDate = new DateTime(1977, 1, 28),
                            InStock = true
                        },
                        new BookModel
                        {
                            Title = "1984",
                            AuthorId = author.Id,
                            PublisherId = publisher.Id,
                            Genre = Genre.Fiction,
                            Price = 14.99m,
                            PublishDate = new DateTime(1949, 6, 8),
                            InStock = true
                        }
                    };
                    context.BookModels.AddRange(books);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}