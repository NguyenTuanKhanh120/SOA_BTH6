using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReportingService.Services
{
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "";
        public List<OrderItemDto> Items { get; set; } = new();
    }

    public interface IOrderClient
    {
        Task<OrderDto?> GetOrderAsync(int id, string? token = null);
    }
}
