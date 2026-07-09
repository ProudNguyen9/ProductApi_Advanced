using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Exceptions;
using ProductApi_Advanced.Models;
using ProductApi_Advanced.Repositories;
using ProductApi_Advanced.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;

    public ProductService(IProductRepository productRepo, ICategoryRepository categoryRepo)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
    }
    public void Add(ProductCreateDto product)
    {


        Product productModel = new Product();
        productModel.Name = product.Name.Trim();
        productModel.Price = product.Price;
        productModel.Quantity = product.Quantity;
        productModel.CategoryId = product.CategoryId;
        productModel.CreatedAt = DateTime.UtcNow;
        if (_productRepo.ExistsByNameAndCategory(product.Name, product.CategoryId))
        {
            throw new BadRequestException("sản phẩm đã tồn tại trong cùng loại ");
        }
        _productRepo.Add(productModel);
        _productRepo.Save();
    }

    public void Delete(int productId)
    {
        if (!_productRepo.Exists(productId))
        {
            throw new NotFoundException("Không tìm thấy sản phẩm.");
        }

        _productRepo.Delete(productId);
        _productRepo.Save();
    }

    public List<ProductResponseDto> GetAll(string? search, int page = 1, int pageSize = 5)
    {
        // Page phải >= 1
        if (page < 1)
        {
            page = 1;
        }

        // PageSize phải >= 1
        if (pageSize < 1)
        {
            pageSize = 5;
        }

        // Giới hạn số bản ghi tối đa mỗi trang
        if (pageSize > 100)
        {
            pageSize = 100;
        }

        // Xóa khoảng trắng đầu cuối của từ khóa
        search = string.IsNullOrWhiteSpace(search)
            ? null
            : search.Trim();

        return _productRepo.GetAll(search, page, pageSize)
          .Select(p => new ProductResponseDto
          {
              Id = p.Id,
              Name = p.Name,
              Price = p.Price,
              Quantity = p.Quantity,
              CategoryName = p.Category?.Name ?? string.Empty,
              CreatedAt = p.CreatedAt,
              UpdatedAt = p.UpdatedAt
          })
          .ToList();
    }

    public ProductResponseDto? GetById(int id)
    {
        var product = _productRepo.GetById(id);

        if (product == null)
        {
            return null;
        }

        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Quantity = product.Quantity,
            CategoryName = product.Category?.Name ?? string.Empty,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    public void Update(int id, ProductUpdateDto product)
    {
        var oldProduct = _productRepo.GetById(id);

        if (oldProduct == null)
        {
            throw new NotFoundException("Không tìm thấy sản phẩm.");
        }

        if (!_categoryRepo.Exists(product.CategoryId))
        {
            throw new NotFoundException("Không tìm thấy loại sản phẩm.");
        }

        var productName = product.Name.Trim();

        if (_productRepo.ExistsByNameAndCategory(productName, product.CategoryId, id))
        {
            throw new NotFoundException("Sản phẩm đã tồn tại trong cùng loại.");
        }

        oldProduct.Name = productName;
        oldProduct.Price = product.Price;
        oldProduct.Quantity = product.Quantity;
        oldProduct.CategoryId = product.CategoryId;
        oldProduct.UpdatedAt = DateTime.UtcNow;

        _productRepo.Update(oldProduct);
        _productRepo.Save();
    }

}
