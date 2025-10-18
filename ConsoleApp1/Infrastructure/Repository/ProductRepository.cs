namespace ConsoleApp1.Infrastructure.Repository
{
    using ConsoleApp1.Dtos;
    using ConsoleApp1.Entities;
    using ConsoleApp1.Interface;
    using Microsoft.EntityFrameworkCore;

    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _appDbContext;


        public ProductRepository()
        {
            _appDbContext = new AppDbContext();
        }
        public List<Product> SearchProducts(ProductFilterDto filter)
        {
            var query = _appDbContext.products.AsQueryable();

            if (!string.IsNullOrEmpty(filter.Name))
                query = query.Where(p => p.Name.ToLower().Contains(filter.Name.ToLower()));

            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);

            if (filter.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == filter.CategoryId);

            if (!string.IsNullOrEmpty(filter.Color))
                query = query.Where(p => p.Color.ToLower().Contains(filter.Color.ToLower()));

            if (!string.IsNullOrEmpty(filter.Brand))
                query = query.Where(p => p.Brand.ToLower().Contains(filter.Brand.ToLower()));

            if (filter.MinStock.HasValue)
                query = query.Where(p => p.Stock >= filter.MinStock.Value);

            switch (filter.SortBy)
            {
                case "PriceAsc":
                    query = query.OrderBy(p => p.Price);
                    break;
                case "PriceDesc":
                    query = query.OrderByDescending(p => p.Price);
                    break;
                case "Name":
                    query = query.OrderBy(p => p.Name);
                    break;
                case "Stock":
                    query = query.OrderBy(p => p.Stock);
                    break;
                default:
                    query = query.OrderBy(p => p.Price);
                    break;
            }

            var skip = (filter.PageNumber - 1) * filter.PageSize;
            return query.Skip(skip).Take(filter.PageSize).ToList();
        }

        public List<Category> GetCategories()
        {
            return _appDbContext.categories.ToList();
        }
    }
}
