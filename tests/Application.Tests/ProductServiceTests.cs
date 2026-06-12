using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Moq;

namespace Application.Tests
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly ProductService _service;
        private readonly Mock<ILoggerAdapter<ProductService>> _loggerMock;
        public ProductServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILoggerAdapter<ProductService>>();
            _service = new ProductService(_unitOfWorkMock.Object, _mapperMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllProducts()
        {
            var products = new List<Product>
            {
                new() { Id = 1, ProductName = "Product A" },
                new() { Id = 2, ProductName = "Product B" }
            };
            var productDtos = new List<ProductDto>
            {
                new() { Id = 1, ProductName = "Product A" },
                new() { Id = 2, ProductName = "Product B" }
            };

            _unitOfWorkMock.Setup(u => u.Products.GetAllAsync()).ReturnsAsync(products);
            _mapperMock.Setup(m => m.Map<IEnumerable<ProductDto>>(products)).Returns(productDtos);

            var result = await _service.GetAllAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsProductDto()
        {
            var product = new Product { Id = 1, ProductName = "Product A" };
            var productDto = new ProductDto { Id = 1, ProductName = "Product A" };

            _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(1)).ReturnsAsync(product);
            _mapperMock.Setup(m => m.Map<ProductDto>(product)).Returns(productDto);

            var result = await _service.GetByIdAsync(1);

            Assert.Equal(1, result.Id);
            Assert.Equal("Product A", result.ProductName);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ThrowsNotFoundException()
        {
            _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(99)).ReturnsAsync((Product?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99));
        }

        [Fact]
        public async Task CreateAsync_ValidDto_ReturnsCreatedProductDto()
        {
            var dto = new CreateProductDto { ProductName = "New Product" };
            var product = new Product { Id = 1, ProductName = "New Product" };
            var productDto = new ProductDto { Id = 1, ProductName = "New Product" };

            _mapperMock.Setup(m => m.Map<Product>(dto)).Returns(product);
            _mapperMock.Setup(m => m.Map<ProductDto>(product)).Returns(productDto);
            _unitOfWorkMock.Setup(u => u.Products.AddAsync(product)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _service.CreateAsync(dto, "admin");

            Assert.Equal("New Product", result.ProductName);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_NonExistingId_ThrowsNotFoundException()
        {
            _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(99)).ReturnsAsync((Product?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(99));
        }

        [Fact]
        public async Task UpdateAsync_NonExistingId_ThrowsNotFoundException()
        {
            _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(99)).ReturnsAsync((Product?)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.UpdateAsync(99, new UpdateProductDto(), "admin"));
        }
    }
}
