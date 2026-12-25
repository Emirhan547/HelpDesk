using FluentValidation;
using HelpDesk.Business.Base;
using HelpDesk.Business.Dtos.CategoryDtos;
using HelpDesk.DataAccess.Repositories.CategoryRepositories;
using HelpDesk.Entities.Concrete;
using Mapster;

namespace HelpDesk.Business.Services.CategoryServices;

public class CategoryService(ICategoryRepository _repository,IValidator<CreateCategoryDto> createValidator,IValidator<UpdateCategoryDto> updateValidator) : ICategoryService
{
    public async Task<BaseResult<object>> CreateAsync(CreateCategoryDto dto)
    {
        var validationResult =await createValidator.ValidateAsync(dto);
        if(!validationResult.IsValid)
        {
            return BaseResult<object>.Fail(validationResult.Errors);
        }
        var value=dto.Adapt<Category>();
       await _repository.CreateAsync(value);
        return BaseResult<object>.Success("Kategori Eklendi");
    }

    public async Task<BaseResult<object>> DeleteAsync(int id)
    {
        var value= await _repository.GetByIdAsync(id);
        if(value == null)
        {
            return BaseResult<object>.Fail("Category not found");
        }
        await _repository.DeleteAsync(value);
       return BaseResult<object>.Success("Kategori Silindi");
    }

    public async Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync()
    {
       var values = await _repository.GetAllAsync();
        var mapped=values.Adapt<List<ResultCategoryDto>>();
        return BaseResult<List<ResultCategoryDto>>.Success(mapped);
    }

    public async Task<BaseResult<ResultCategoryDto>> GetByIdAsync(int id)
    {
        var value = await _repository.GetByIdAsync(id);
        if(value is null)
        {
            return BaseResult<ResultCategoryDto>.Fail("Category not found");
        }
        var mapped=value.Adapt<ResultCategoryDto>();
        return BaseResult<ResultCategoryDto>.Success(mapped);
    }

    public async Task<BaseResult<object>> UpdateAsync(UpdateCategoryDto dto)
    {
        var validationResult = await updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return BaseResult<object>.Fail(validationResult.Errors);
        }
        var values = await _repository.GetByIdAsync(dto.Id);
        if (values == null)
        {
            return BaseResult<object>.Fail("Kategori bulunamadı");
        }
        var mapped = dto.Adapt(values);
        await _repository.UpdateAsync(mapped);
        return BaseResult<object>.Success(values);
    }
}
