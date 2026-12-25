using Azure;
using FluentValidation;
using HelpDesk.Business.Dtos.CategoryDtos;
using HelpDesk.Business.Services.CategoryServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(ICategoryService _service,IValidator<CreateCategoryDto> _validator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var values = await _service.GetAllAsync();
            return values.IsSuccessful ? Ok(values) : BadRequest(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var values = await _service.GetByIdAsync(id);
            return values.IsSuccessful ? Ok(values) : BadRequest(values);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {

            var response = await _service.CreateAsync(dto);
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateCategoryDto dto)
        {
          var values=  await _service.UpdateAsync(dto);
            return values.IsSuccessful ? Ok(values) : BadRequest(values);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
          var values=  await _service.DeleteAsync(id);
            return values.IsSuccessful ? Ok(values) : BadRequest(values);
        }
    }
}
