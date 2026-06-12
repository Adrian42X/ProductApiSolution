using Application.DTOs;

namespace Application.Interfaces
{
    public interface IItemService
    {
        Task<IEnumerable<ItemDto>> GetAllAsync();
        Task<PagedResult<ItemDto>> GetPagedAsync(PagedRequest request);
        Task<IEnumerable<ItemDto>> GetByProductIdAsync(int productId);
        Task<ItemDto> GetByIdAsync(int id);
        Task<ItemDto> CreateAsync(CreateItemDto dto);
        Task<ItemDto> UpdateAsync(int id, UpdateItemDto dto);
        Task DeleteAsync(int id);
    }
}
