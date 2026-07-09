using Microsoft.EntityFrameworkCore;
using ProductApi_Advanced.Data;
using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Product> GetAll(string? search, int page = 1, int pageSize = 5)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        return query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public Product? GetById(int id)
    {
        return _context.Products
            .Include(p => p.Category)
            .FirstOrDefault(p => p.Id == id);
    }

    public void Add(Product product)
    {
        _context.Products.Add(product);
    }
    public void Update(Product product)
    {
        _context.Products.Update(product);
    }
    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }
    public void Delete(int productId)
    {
        var product = _context.Products.Find(productId);

        if (product != null)
        {
            _context.Products.Remove(product);
        }
    }
    public bool ExistsByNameAndCategory(string name, int categoryId)
    {
        return _context.Products.Any(p =>
            p.Name == name &&
            p.CategoryId == categoryId);
    }

    public bool ExistsByNameAndCategory(string name, int categoryId, int exceptProductId)
    {
        return _context.Products.Any(p =>
            p.Id != exceptProductId &&
            p.Name == name &&
            p.CategoryId == categoryId);
    }

    public void Save()
    {
        _context.SaveChanges();
    }
    public bool Exists(int id)
    {
        return _context.Products.Any(p => p.Id == id);
    }
}
