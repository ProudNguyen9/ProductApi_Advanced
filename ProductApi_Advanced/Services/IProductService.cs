using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Services;

public interface IProductService
{
    List<ProductResponseDto> GetAll(string? search, int page = 1, int pageSize = 5);

    ProductResponseDto ? GetById(int id);

    void Add(ProductCreateDto product);

    void Update(int id,ProductUpdateDto product);

    void Delete(int productid);
}