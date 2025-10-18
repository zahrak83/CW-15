namespace ConsoleApp1.Dtos
{
    public class ProductFilterDto
    {
        public string? Name { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? CategoryId { get; set; }
        public string Color { get; set; }
        public string Brand { get; set; }
        public int? MinStock { get; set; }
        public string SortBy { get; set; } = "PriceAsc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 5;
    }
}
    
