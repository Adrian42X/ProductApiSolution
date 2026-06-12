using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests
{
    public class ProductRepositoryTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllProducts()
        {
            using var context = CreateContext();
            context.Products.AddRange(
                new Product { ProductName = "A", CreatedBy = "admin", CreatedOn = DateTime.UtcNow },
                new Product { ProductName = "B", CreatedBy = "admin", CreatedOn = DateTime.UtcNow }
            );
            await context.SaveChangesAsync();

            var repo = new ProductRepository(context);
            var result = await repo.GetAllAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsProduct()
        {
            using var context = CreateContext();
            var product = new Product { ProductName = "A", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var repo = new ProductRepository(context);
            var result = await repo.GetByIdAsync(product.Id);

            Assert.NotNull(result);
            Assert.Equal("A", result.ProductName);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            using var context = CreateContext();
            var repo = new ProductRepository(context);

            var result = await repo.GetByIdAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_SavesProduct()
        {
            using var context = CreateContext();
            var repo = new ProductRepository(context);
            var product = new Product { ProductName = "New", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };

            await repo.AddAsync(product);
            await context.SaveChangesAsync();

            Assert.Equal(1, context.Products.Count());
        }

        [Fact]
        public async Task Delete_RemovesProduct()
        {
            using var context = CreateContext();
            var product = new Product { ProductName = "A", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var repo = new ProductRepository(context);
            repo.Delete(product);
            await context.SaveChangesAsync();

            Assert.Equal(0, context.Products.Count());
        }
    }
}
