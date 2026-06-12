using API.Controllers;
using Application.DTOs;
using Application.Interfaces;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace API.Tests
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _serviceMock;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _serviceMock = new Mock<IProductService>();
            _controller = new ProductsController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithProducts()
        {
            var pagedResult = new PagedResult<ProductDto>
            {
                Data = new List<ProductDto> { new() { Id = 1, ProductName = "Product A" } },
                TotalCount = 1,
                Page = 1,
                PageSize = 10
            };

            var request = new PagedRequest { Page = 1, PageSize = 10 };

            _serviceMock
                .Setup(s => s.GetPagedAsync(It.IsAny<PagedRequest>()))
                .ReturnsAsync(pagedResult);

            var result = await _controller.GetAll(request);

            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<PagedResult<ProductDto>>(ok.Value);
            Assert.Single(data.Data);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsOk()
        {
            var product = new ProductDto { Id = 1, ProductName = "Product A" };
            _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(product);

            var result = await _controller.GetById(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<ProductDto>(ok.Value);
            Assert.Equal(1, data.Id);
        }

        [Fact]
        public async Task GetById_NonExistingId_ThrowsNotFoundException()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(99))
                .ThrowsAsync(new NotFoundException("Product", 99));

            await Assert.ThrowsAsync<NotFoundException>(
                () => _controller.GetById(99));
        }

        [Fact]
        public async Task Delete_ExistingId_ReturnsNoContent()
        {
            _serviceMock.Setup(s => s.DeleteAsync(1)).Returns(Task.CompletedTask);

            var result = await _controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}
