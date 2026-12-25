using HelpDesk.Business.Base;
using HelpDesk.Business.Dtos.CategoryDtos;

namespace HelpDesk.Business.Services.CategoryServices;

public interface ICategoryService
{
    Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync();
    Task<BaseResult<ResultCategoryDto>> GetByIdAsync(int id);
    Task<BaseResult<object>> CreateAsync(CreateCategoryDto dto);
    Task<BaseResult<object>> DeleteAsync(int id);
    Task<BaseResult<object>> UpdateAsync(UpdateCategoryDto dto);
}
