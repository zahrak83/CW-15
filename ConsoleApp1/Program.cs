using ConsoleApp1.Dtos;
using ConsoleApp1.Services;
class Program
{
    static void Main(string[] args)
    {
        var productService = new ProductService();
        bool exit = false;

        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("=== PRODUCT FILTER ===");

            var filter = new ProductFilterDto();

           
            Console.Write("Product Name: ");
            filter.Name = Console.ReadLine();

            Console.Write("Brand(Apple,Samsung,Xiaomi,ASUS,Hp,Sony): ");
            filter.Brand = Console.ReadLine();

            Console.Write("Min Price: ");
            if (decimal.TryParse(Console.ReadLine(), out var minPrice))
                filter.MinPrice = minPrice;

            Console.Write("Max Price: ");
            if (decimal.TryParse(Console.ReadLine(), out var maxPrice))
                filter.MaxPrice = maxPrice;

            var categories = productService.GetCategories();
            Console.WriteLine("\nCategories:");
            foreach (var c in categories)
            {
                Console.WriteLine($"{c.Id}. {c.Name}");
            }

            Console.Write("Category ID (Enter to skip): ");
            if (int.TryParse(Console.ReadLine(), out var catId))
                filter.CategoryId = catId;

            Console.Write("Color(Black,White,Blue,Silver,Gray,Pink): ");
            filter.Color = Console.ReadLine();

            Console.Write("Min Stock: ");
            if (int.TryParse(Console.ReadLine(), out var minStock))
                filter.MinStock = minStock;

            Console.WriteLine("\nSort by:");
            Console.WriteLine("1. Price Ascending");
            Console.WriteLine("2. Price Descending");
            Console.WriteLine("3. Name");
            Console.WriteLine("4. Stock");
            Console.Write("Your choice (default = Price Ascending): ");
            var sortChoice = Console.ReadLine();
            filter.SortBy = sortChoice switch
            {
                "2" => "PriceDesc",
                "3" => "Name",
                "4" => "Stock",
                _ => "PriceAsc"
            };

            ShowProducts(productService, filter);
        }
    }

    static void ShowProducts(ProductService productService, ProductFilterDto filter)
    {
        bool backToMenu = false;

        while (!backToMenu)
        {
            Console.Clear();
            var products = productService.GetProducts(filter);

            Console.WriteLine($"=== Page {filter.PageNumber} ===");

            if (products.Count == 0)
            {
                Console.WriteLine("No products found.");
            }
            else
            {
                foreach (var p in products)
                {
                    Console.WriteLine($"{p.Id}. {p.Name} | {p.Brand} | ${p.Price} | {p.Color} | Stock: {p.Stock} | Category: {p.Category?.Name}");
                }
            }

            Console.WriteLine("\nCommands:");
            Console.WriteLine("[N] Next page");
            Console.WriteLine("[P] Back page");
            Console.WriteLine("[B] Back to filter menu");
            Console.WriteLine("[E] Exit");

            var key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.N:
                    filter.PageNumber++;
                    break;
                case ConsoleKey.P:
                    if (filter.PageNumber > 1)
                        filter.PageNumber--;
                    break;
                case ConsoleKey.B:
                    backToMenu = true;
                    break;
                case ConsoleKey.E:
                    Environment.Exit(0);
                    break;
            }
        }
    }
}
