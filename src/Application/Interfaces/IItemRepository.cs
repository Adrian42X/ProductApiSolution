using Domain.Entities;

namespace Application.Interfaces
{
    public interface IItemRepository
    {
        Task<(IEnumerable<Item> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
        Task<IEnumerable<Item>> GetAllAsync();
        Task<IEnumerable<Item>> GetByProductIdAsync(int productId);
        Task<Item?> GetByIdAsync(int id);
        Task AddAsync(Item item);
        void Update(Item item);
        void Delete(Item item);
    }
}
