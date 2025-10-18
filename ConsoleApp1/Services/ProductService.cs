using ConsoleApp1.Dtos;
using ConsoleApp1.Entities;
using ConsoleApp1.Infrastructure.Repository;
using ConsoleApp1.Interface;

namespace ConsoleApp1.Services
{

    public class ProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService()
        {
            _productRepository = new ProductRepository();
        }
        public List<Product> GetProducts(ProductFilterDto filter)
        {
            return _productRepository.SearchProducts(filter);
        }
        public List<Category> GetCategories()
        {
            return _productRepository.GetCategories();
        }
    }
}