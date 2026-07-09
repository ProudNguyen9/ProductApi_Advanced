using ProductApi_Advanced.Data;
using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Category> GetAll()
    {
        return _context.Categories
            .OrderBy(c => c.Id)
            .ToList();
    }

    public bool Exists(int id)
    {
        return _context.Categories.Any(c => c.Id == id);
    }
}
