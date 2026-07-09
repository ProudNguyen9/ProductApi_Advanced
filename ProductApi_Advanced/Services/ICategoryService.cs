using ProductApi_Advanced.DTOs;

namespace ProductApi_Advanced.Services;

public interface ICategoryService
{
    List<CategoryResponseDto> GetAll();
}
