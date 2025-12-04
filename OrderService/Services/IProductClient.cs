using System.Threading.Tasks;

namespace OrderService.Services
{
    public interface IProductClient
    {
        Task<ProductDto?> GetProductAsync(int productId, string? token = null);
        Task<bool> DecrementStockAsync(int productId, int quantity, string? token = null);
        Task<bool> IncrementStockAsync(int productId, int quantity, string? token = null);
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
