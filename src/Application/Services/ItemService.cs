using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILoggerAdapter<ItemService> _logger;
        public ItemService(IUnitOfWork unitOfWork, IMapper mapper, ILoggerAdapter<ItemService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<ItemDto>> GetAllAsync()
        {
            var items = await _unitOfWork.Items.GetAllAsync();
            return _mapper.Map<IEnumerable<ItemDto>>(items);
        }

        public async Task<IEnumerable<ItemDto>> GetByProductIdAsync(int productId)
        {
            var items = await _unitOfWork.Items.GetByProductIdAsync(productId);
            return _mapper.Map<IEnumerable<ItemDto>>(items);
        }

        public async Task<ItemDto> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(id)
                ?? throw new NotFoundException(nameof(Item), id);
            return _mapper.Map<ItemDto>(item);
        }

        public async Task<ItemDto> CreateAsync(CreateItemDto dto)
        {
            var productExists = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
            if (productExists is null)
                throw new NotFoundException(nameof(Product), dto.ProductId);

            var item = _mapper.Map<Item>(dto);
            await _unitOfWork.Items.AddAsync(item);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ItemDto>(item);
        }

        public async Task<ItemDto> UpdateAsync(int id, UpdateItemDto dto)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(id)
                ?? throw new NotFoundException(nameof(Item), id);

            _mapper.Map(dto, item);
            _unitOfWork.Items.Update(item);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ItemDto>(item);
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _unitOfWork.Items.GetByIdAsync(id)
                ?? throw new NotFoundException(nameof(Item), id);

            _unitOfWork.Items.Delete(item);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<PagedResult<ItemDto>> GetPagedAsync(PagedRequest request)
        {
            var (items, totalCount) = await _unitOfWork.Items.GetPagedAsync(request.Page, request.PageSize);

            return new PagedResult<ItemDto>
            {
                Data = _mapper.Map<IEnumerable<ItemDto>>(items),
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }
    }
}
