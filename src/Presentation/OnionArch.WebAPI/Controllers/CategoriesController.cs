using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnionArch.Application.Dtos.Category;
using OnionArch.Application.Services.Interfaces;

namespace OnionArch.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllCategories()
    {
        var response = await categoryService.GetAllCategoriesAsync();
        return Ok(response);
    }
    [HttpPost]
    public async Task<IActionResult> Create(CategoryCreateDto categoryDto)
    {
        var response = await categoryService.CreateCategoryAsync(categoryDto);
        return Ok(response);
    }

}