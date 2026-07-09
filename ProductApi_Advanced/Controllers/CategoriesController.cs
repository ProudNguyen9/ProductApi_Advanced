using Microsoft.AspNetCore.Mvc;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Models;
using ProductApi_Advanced.Services;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var categories = _categoryService.GetAll();

        return Ok(new ApiResponse<List<CategoryResponseDto>>
        {
            Success = true,
            Message = "Lấy danh sách loại sản phẩm thành công",
            Data = categories
        });
    }
}
