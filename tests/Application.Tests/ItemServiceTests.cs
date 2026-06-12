using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Moq;

namespace Application.Tests
{
    public class ItemServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly ItemService _service;
        private readonly Mock<ILoggerAdapter<ItemService>> _loggerMock;
        public ItemServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _loggerMock = new Mock<ILoggerAdapter<ItemService>>();
            _service = new ItemService(_unitOfWorkMock.Object, _mapperMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsItemDto()
        {
            var item = new Item { Id = 1, ProductId = 1, Quantity = 10 };
            var itemDto = new ItemDto { Id = 1, ProductId = 1, Quantity = 10 };

            _unitOfWorkMock.Setup(u => u.Items.GetByIdAsync(1)).ReturnsAsync(item);
            _mapperMock.Setup(m => m.Map<ItemDto>(item)).Returns(itemDto);

            var result = await _service.GetByIdAsync(1);

            Assert.Equal(1, result.Id);
            Assert.Equal(10, result.Quantity);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ThrowsNotFoundException()
        {
            _unitOfWorkMock.Setup(u => u.Items.GetByIdAsync(99)).ReturnsAsync((Item?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99));
        }

        [Fact]
        public async Task CreateAsync_ProductNotFound_ThrowsNotFoundException()
        {
            var dto = new CreateItemDto { ProductId = 99, Quantity = 5 };

            _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(99)).ReturnsAsync((Product?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(dto));
        }

        [Fact]
        public async Task CreateAsync_ValidDto_ReturnsCreatedItemDto()
        {
            var dto = new CreateItemDto { ProductId = 1, Quantity = 5 };
            var item = new Item { Id = 1, ProductId = 1, Quantity = 5 };
            var itemDto = new ItemDto { Id = 1, ProductId = 1, Quantity = 5 };
            var product = new Product { Id = 1, ProductName = "Product A" };

            _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(1)).ReturnsAsync(product);
            _mapperMock.Setup(m => m.Map<Item>(dto)).Returns(item);
            _mapperMock.Setup(m => m.Map<ItemDto>(item)).Returns(itemDto);
            _unitOfWorkMock.Setup(u => u.Items.AddAsync(item)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _service.CreateAsync(dto);

            Assert.Equal(5, result.Quantity);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_NonExistingId_ThrowsNotFoundException()
        {
            _unitOfWorkMock.Setup(u => u.Items.GetByIdAsync(99)).ReturnsAsync((Item?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(99));
        }
    }
}
