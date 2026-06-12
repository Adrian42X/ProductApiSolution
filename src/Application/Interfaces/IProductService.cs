using Application.DTOs;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto> GetByIdAsync(int id);
        Task<PagedResult<ProductDto>> GetPagedAsync(PagedRequest request);
        Task<ProductDto> CreateAsync(CreateProductDto dto, string createdBy);
        Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string modifiedBy);
        Task DeleteAsync(int id);
    }
}
