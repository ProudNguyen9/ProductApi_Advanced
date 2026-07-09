using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Repositories;

namespace ProductApi_Advanced.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepo;

    public CategoryService(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public List<CategoryResponseDto> GetAll()
    {
        return _categoryRepo.GetAll()
            .Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToList();
    }
}
