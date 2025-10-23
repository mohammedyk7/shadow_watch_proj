using BCrypt.Net;
using CrimeManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CrimeManagementApi.Data
{
    /// <summary>
    /// Seeds the database with a default admin account and ensures all migrations are applied.
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            try
            {
                // ======================================================
                // 🔹 Apply all pending migrations (creates tables safely)
                // ======================================================
                await context.Database.MigrateAsync();

                // ======================================================
                // 🔹 Check if Users table already contains data
                // ======================================================
                if (await context.Users.AnyAsync())
                    return; //  Already seeded, skip

                // ======================================================
                // 🔹 Create default Admin user
                // ======================================================
                // ======================================================
                // 🔹 Create or verify default Admin user
                // ======================================================
                if (!await context.Users.AnyAsync(u => u.Email == "admin@crimeapi.com"))
                {
                    var admin = new User
                    {
                        Username = "admin",
                        Email = "admin@crimeapi.com",
                        FullName = "System Administrator",
                        Role = "Admin",
                        ClearanceLevel = Models.Enums.ClearanceLevel.Critical,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                        CreatedAt = DateTime.UtcNow
                    };

                    context.Users.Add(admin);
                    await context.SaveChangesAsync();
                    Console.WriteLine(" Default admin user created successfully.");
                }
                else
                {
                    Console.WriteLine(" Admin user already exists — skipping seeding.");
                }


                // ======================================================
                // 🔹 Insert and Save
                // ======================================================
                

                Console.WriteLine(" Database seeded successfully with default Admin user.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Database seeding failed: {ex.Message}");
                throw;
            }
        }
    }
}
