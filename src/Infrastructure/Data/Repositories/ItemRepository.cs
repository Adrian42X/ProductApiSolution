using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly ApplicationDbContext _context;

        public ItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Item>> GetAllAsync()
            => await _context.Items.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<Item>> GetByProductIdAsync(int productId)
            => await _context.Items.AsNoTracking()
                .Where(i => i.ProductId == productId)
                .ToListAsync();

        public async Task<Item?> GetByIdAsync(int id)
            => await _context.Items.FirstOrDefaultAsync(i => i.Id == id);

        public async Task AddAsync(Item item)
            => await _context.Items.AddAsync(item);

        public void Update(Item item)
            => _context.Items.Update(item);

        public void Delete(Item item)
            => _context.Items.Remove(item);

        public async Task<(IEnumerable<Item> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
        {
            var totalCount = await _context.Items.CountAsync();
            var items = await _context.Items
                .AsNoTracking()
                .OrderBy(i => i.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
