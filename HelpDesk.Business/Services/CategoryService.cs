using HelpDesk.Business.Dtos.CategoryDtos;
using HelpDesk.DataAccess.Repositories.CategoryRepositories;
using HelpDesk.Entities.Concrete;
using Mapster;

namespace HelpDesk.Business.Services;

public class CategoryService(ICategoryRepository _repository) : ICategoryService
{
    public Task CreateAsync(CreateCategoryDto dto)
    {
       var value=dto.Adapt<Category>();
       return _repository.CreateAsync(value);
    }

    public async Task DeleteAsync(int id)
    {
        var value= await _repository.GetByIdAsync(id);
        await _repository.DeleteAsync(value);
    }

    public async Task<List<ResultCategoryDto>> GetAllAsync()
    {
       var values = await _repository.GetAllAsync();
        return values.Adapt<List<ResultCategoryDto>>();
    }

    public async Task<ResultCategoryDto> GetByIdAsync(int id)
    {
        var values = await _repository.GetByIdAsync(id);
        return values.Adapt<ResultCategoryDto>();
    }

    public async Task UpdateAsync(UpdateCategoryDto dto)
    {
        var value = dto.Adapt<Category>();
        await _repository.UpdateAsync(value);
    }
}
