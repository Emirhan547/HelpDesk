


using FluentValidation;
using HelpDesk.Business.Dtos.CategoryDtos;

namespace HelpDesk.Business.Validations.CategoryValidations;

public sealed  class UpdateCategoryValidation:AbstractValidator<UpdateCategoryDto>
{
    public UpdateCategoryValidation()
    {
        RuleFor(c => c.Id).NotEmpty().WithMessage("Kategori Id Boş geçilemez");
        RuleFor(c => c.Name).NotEmpty().WithMessage("Kategori Boş geçilemez");
        RuleFor(c => c.Name).MaximumLength(50).WithMessage("Kategori 50 karakterden uzun olamaz");
        RuleFor(c => c.Description).NotEmpty().WithMessage("Açıklama Boş geçilemez");
        RuleFor(c => c.IsActive).NotNull().WithMessage("Aktiflik durumu boş geçilemez");
    }
}
