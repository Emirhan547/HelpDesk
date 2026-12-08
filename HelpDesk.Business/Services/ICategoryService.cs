

using HelpDesk.Business.Dtos.CategoryDtos;

namespace HelpDesk.Business.Services;

public interface ICategoryService
{
    Task<List<ResultCategoryDto>> GetAllAsync();
    Task<ResultCategoryDto> GetByIdAsync(int id);
    Task CreateAsync(CreateCategoryDto dto);
    Task UpdateAsync(UpdateCategoryDto dto);
    Task DeleteAsync(int id);
}
