using System.Threading.Tasks;

namespace ReportingService.Services
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public interface IProductClient
    {
        Task<ProductDto?> GetProductAsync(int id, string? token = null);
        // Optional: get sales count for product in time range via OrderService instead
    }
}
