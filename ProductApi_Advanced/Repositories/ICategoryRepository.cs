using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Repositories;

public interface ICategoryRepository
{
    List<Category> GetAll();

    bool Exists(int id);
}
