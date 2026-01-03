using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Interfaces;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Entities.Base;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Base
{
    public class GWCrudService<T, TDto>
        where T : BaseEntity
        where TDto : IDto
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IApiService _apiService;
        string BaseUrl;

        public GWCrudService(ApplicationDbContext dbContext, IMapper mapper, string split, string controllerName) 
        {
            BaseUrl = $"api/{split}/{controllerName}";
            _dbContext = dbContext;
            _mapper = mapper;
            _apiService = new ApiService(BaseUrl);
        }

        public async Task<ResultModel<IEnumerable<TDto>>> GetAllAsync()
        {
            //Get all from the api
            var items = (await _apiService.GetAsync<IEnumerable<TDto>>(BaseUrl)).ToList();
            if (items is null || !items.Any()) return ResultModel<IEnumerable<TDto>>.Failure(ErrorType.NotFound, "No items found");
                        
            // Return items
            return ResultModel<IEnumerable<TDto>>.Success(items);
        }

        public async Task<ResultModel<TDto>> GetByIdAsync(Guid id)
        {
            //Get item from the api
            var item = await _apiService.GetAsync<TDto>($"{BaseUrl}/{id}");
            if (item is null) return ResultModel<TDto>.Failure(ErrorType.NotFound, "Item not found");

            return ResultModel<TDto>.Success(item);
        }

        public async Task<ResultModel<TDto>> UpdateAsync(Guid id, TDto itemDto)
        {
            // Update item via api
            var updatedItem = await _apiService.PutAsync<TDto>($"{BaseUrl}/{id}", itemDto);
            if (updatedItem is null) return ResultModel<TDto>.Failure(ErrorType.NotFound, "Item not found");

            return ResultModel<TDto>.Success(updatedItem);
        }

        public async Task<ResultModel<TDto>> CreateAsync(TDto itemDto)
        {
            //Create item via api
            var createdItem = await _apiService.PostAsync<TDto>(BaseUrl, itemDto);
            if (createdItem is null) return ResultModel<TDto>.Failure(ErrorType.Validation, "Failed to create item");

            return ResultModel<TDto>.Success(createdItem);
        }

        public async Task<ResultModel<bool>> DeleteAsync(Guid id)
        {
            //Delete the item from the API
            bool isDeleted = await _apiService.DeleteAsync(BaseUrl, id);

            if (!isDeleted)
                return ResultModel<bool>.Failure(ErrorType.NotFound, "Item not found or could not be deleted");

            return ResultModel<bool>.Success(true);
        }
    }
}
