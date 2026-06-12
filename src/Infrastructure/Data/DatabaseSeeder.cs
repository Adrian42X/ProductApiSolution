using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Data
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

            try
            {
                await context.Database.MigrateAsync();

                if (!context.Products.Any())
                {
                    var products = new List<Product>
                    {
                        new()
                        {
                            ProductName = "Laptop Pro 15",
                            CreatedBy = "seed",
                            CreatedOn = DateTime.UtcNow
                        },
                        new()
                        {
                            ProductName = "Wireless Mouse",
                            CreatedBy = "seed",
                            CreatedOn = DateTime.UtcNow
                        },
                        new()
                        {
                            ProductName = "Mechanical Keyboard",
                            CreatedBy = "seed",
                            CreatedOn = DateTime.UtcNow
                        }
                    };

                    await context.Products.AddRangeAsync(products);
                    await context.SaveChangesAsync();

                    var items = new List<Item>
                    {
                        new() { ProductId = products[0].Id, Quantity = 10 },
                        new() { ProductId = products[0].Id, Quantity = 5 },
                        new() { ProductId = products[1].Id, Quantity = 50 },
                        new() { ProductId = products[2].Id, Quantity = 20 }
                    };

                    await context.Items.AddRangeAsync(items);
                    await context.SaveChangesAsync();

                    logger.LogInformation("Database seeded successfully.");
                }
                else
                {
                    logger.LogInformation("Database already contains data — skipping seed.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");
                throw;
            }
        }
    }
}