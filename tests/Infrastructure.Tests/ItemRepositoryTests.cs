using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests
{
    public class ItemRepositoryTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        private Product CreateProduct(ApplicationDbContext context)
        {
            var product = new Product
            {
                ProductName = "Test Product",
                CreatedBy = "admin",
                CreatedOn = DateTime.UtcNow
            };
            context.Products.Add(product);
            context.SaveChanges();
            return product;
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllItems()
        {
            using var context = CreateContext();
            var product = CreateProduct(context);

            context.Items.AddRange(
                new Item { ProductId = product.Id, Quantity = 5 },
                new Item { ProductId = product.Id, Quantity = 10 }
            );
            await context.SaveChangesAsync();

            var repo = new ItemRepository(context);
            var result = await repo.GetAllAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsItem()
        {
            using var context = CreateContext();
            var product = CreateProduct(context);
            var item = new Item { ProductId = product.Id, Quantity = 5 };
            context.Items.Add(item);
            await context.SaveChangesAsync();

            var repo = new ItemRepository(context);
            var result = await repo.GetByIdAsync(item.Id);

            Assert.NotNull(result);
            Assert.Equal(5, result.Quantity);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            using var context = CreateContext();
            var repo = new ItemRepository(context);

            var result = await repo.GetByIdAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByProductIdAsync_ReturnsOnlyItemsForProduct()
        {
            using var context = CreateContext();
            var product1 = CreateProduct(context);
            var product2 = new Product { ProductName = "Product 2", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
            context.Products.Add(product2);
            await context.SaveChangesAsync();

            context.Items.AddRange(
                new Item { ProductId = product1.Id, Quantity = 5 },
                new Item { ProductId = product1.Id, Quantity = 10 },
                new Item { ProductId = product2.Id, Quantity = 3 }
            );
            await context.SaveChangesAsync();

            var repo = new ItemRepository(context);
            var result = await repo.GetByProductIdAsync(product1.Id);

            Assert.Equal(2, result.Count());
            Assert.All(result, i => Assert.Equal(product1.Id, i.ProductId));
        }

        [Fact]
        public async Task AddAsync_SavesItem()
        {
            using var context = CreateContext();
            var product = CreateProduct(context);
            var repo = new ItemRepository(context);
            var item = new Item { ProductId = product.Id, Quantity = 15 };

            await repo.AddAsync(item);
            await context.SaveChangesAsync();

            Assert.Equal(1, context.Items.Count());
            Assert.Equal(15, context.Items.First().Quantity);
        }

        [Fact]
        public async Task Update_ChangesQuantity()
        {
            using var context = CreateContext();
            var product = CreateProduct(context);
            var item = new Item { ProductId = product.Id, Quantity = 5 };
            context.Items.Add(item);
            await context.SaveChangesAsync();

            var repo = new ItemRepository(context);
            item.Quantity = 99;
            repo.Update(item);
            await context.SaveChangesAsync();

            var updated = await context.Items.FindAsync(item.Id);
            Assert.Equal(99, updated!.Quantity);
        }

        [Fact]
        public async Task Delete_RemovesItem()
        {
            using var context = CreateContext();
            var product = CreateProduct(context);
            var item = new Item { ProductId = product.Id, Quantity = 5 };
            context.Items.Add(item);
            await context.SaveChangesAsync();

            var repo = new ItemRepository(context);
            repo.Delete(item);
            await context.SaveChangesAsync();

            Assert.Equal(0, context.Items.Count());
        }

        [Fact]
        public async Task GetPagedAsync_ReturnsCorrectPage()
        {
            using var context = CreateContext();
            var product = CreateProduct(context);

            context.Items.AddRange(
                new Item { ProductId = product.Id, Quantity = 1 },
                new Item { ProductId = product.Id, Quantity = 2 },
                new Item { ProductId = product.Id, Quantity = 3 },
                new Item { ProductId = product.Id, Quantity = 4 },
                new Item { ProductId = product.Id, Quantity = 5 }
            );
            await context.SaveChangesAsync();

            var repo = new ItemRepository(context);
            var (items, totalCount) = await repo.GetPagedAsync(page: 2, pageSize: 2);

            Assert.Equal(5, totalCount);
            Assert.Equal(2, items.Count());
        }

        [Fact]
        public async Task GetPagedAsync_FirstPage_ReturnsCorrectItems()
        {
            using var context = CreateContext();
            var product = CreateProduct(context);

            context.Items.AddRange(
                new Item { ProductId = product.Id, Quantity = 10 },
                new Item { ProductId = product.Id, Quantity = 20 },
                new Item { ProductId = product.Id, Quantity = 30 }
            );
            await context.SaveChangesAsync();

            var repo = new ItemRepository(context);
            var (items, totalCount) = await repo.GetPagedAsync(page: 1, pageSize: 2);

            Assert.Equal(3, totalCount);
            Assert.Equal(2, items.Count());
        }
    }
}