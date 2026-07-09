using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Exceptions;
using ProductApi_Advanced.Models;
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
                Name = c.Name,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            })
            .ToList();
    }

    public CategoryResponseDto? GetById(int id)
    {
        var category = _categoryRepo.GetById(id);

        if (category == null)
        {
            return null;
        }

        return new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }

    public void Add(CategoryCreateDto category)
    {
        var categoryName = category.Name.Trim();

        if (string.IsNullOrWhiteSpace(categoryName))
        {
            throw new BadRequestException("Tên loại sản phẩm không được để trống.");
        }

        if (_categoryRepo.ExistsByName(categoryName))
        {
            throw new BadRequestException("Loại sản phẩm đã tồn tại.");
        }

        var categoryModel = new Category
        {
            Name = categoryName,
            CreatedAt = DateTime.UtcNow
        };

        _categoryRepo.Add(categoryModel);
        _categoryRepo.Save();
    }

    public void Update(int id, CategoryUpdateDto category)
    {
        var oldCategory = _categoryRepo.GetById(id);

        if (oldCategory == null)
        {
            throw new NotFoundException("Không tìm thấy loại sản phẩm.");
        }

        var categoryName = category.Name.Trim();

        if (string.IsNullOrWhiteSpace(categoryName))
        {
            throw new BadRequestException("Tên loại sản phẩm không được để trống.");
        }

        if (_categoryRepo.ExistsByName(categoryName, id))
        {
            throw new BadRequestException("Loại sản phẩm đã tồn tại.");
        }

        oldCategory.Name = categoryName;
        oldCategory.UpdatedAt = DateTime.UtcNow;

        _categoryRepo.Update(oldCategory);
        _categoryRepo.Save();
    }

    public void Delete(int id)
    {
        if (!_categoryRepo.Exists(id))
        {
            throw new NotFoundException("Không tìm thấy loại sản phẩm.");
        }

        if (_categoryRepo.HasProducts(id))
        {
            throw new BadRequestException("Không thể xóa loại sản phẩm đang có sản phẩm.");
        }
        _categoryRepo.Delete(id);
        _categoryRepo.Save();
    }
    public void Restore(int id)
    {
        var category = _categoryRepo.GetByIdIncludingDeleted(id);

        if (category == null)
        {
            throw new NotFoundException("Không tìm thấy loại sản phẩm.");
        }

        if (!category.IsDeleted)
        {
            throw new BadRequestException("Loại sản phẩm chưa bị xóa.");
        }

        category.IsDeleted = false;
        category.UpdatedAt = DateTime.UtcNow;
        _categoryRepo.Update(category);
        _categoryRepo.Save();
    }
}
