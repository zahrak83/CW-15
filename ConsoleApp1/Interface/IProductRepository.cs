using ConsoleApp1.Dtos;
using ConsoleApp1.Entities;

namespace ConsoleApp1.Interface
{
    public interface IProductRepository
    {
        List<Product> SearchProducts(ProductFilterDto filter);
        List<Category> GetCategories();
    }
}
