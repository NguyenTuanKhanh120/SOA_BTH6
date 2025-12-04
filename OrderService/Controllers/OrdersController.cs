using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Dtos;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IProductClient _productClient;

        public OrdersController(AppDbContext db, IProductClient productClient)
        {
            _db = db;
            _productClient = productClient;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _db.Orders.Include(o => o.Items).ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // lấy token từ header (pass cho ProductService)
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            var token = authHeader?.StartsWith("Bearer ") == true ? authHeader!["Bearer ".Length..] : null;

            // 1) Check stock for all items
            foreach (var it in req.Items)
            {
                var prod = await _productClient.GetProductAsync(it.ProductId, token);
                if (prod == null) return BadRequest($"Product {it.ProductId} not found");
                if (prod.Quantity < it.Quantity) return BadRequest($"Insufficient stock for product {it.ProductId}");
            }

            // 2) Create order record
            var order = new Order
            {
                CustomerName = req.CustomerName,
                CustomerEmail = req.CustomerEmail,
                Status = "pending",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            foreach (var it in req.Items)
            {
                order.Items.Add(new OrderItem
                {
                    ProductId = it.ProductId,
                    ProductName = "", // will fill soon
                    Quantity = it.Quantity,
                    UnitPrice = 0m
                });
            }

            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                // fill prices and names, compute total
                decimal total = 0m;
                for (int i = 0; i < req.Items.Count; i++)
                {
                    var it = req.Items[i];
                    var prod = await _productClient.GetProductAsync(it.ProductId, token);
                    order.Items.ElementAt(i).UnitPrice = prod!.Price;
                    order.Items.ElementAt(i).ProductName = prod.Name;
                    order.Items.ElementAt(i).TotalPrice = prod.Price * it.Quantity;
                    total += order.Items.ElementAt(i).TotalPrice;
                }
                order.TotalAmount = total;

                _db.Orders.Add(order);
                await _db.SaveChangesAsync();

                // 3) Reserve stock: decrement for each item. If any fail => compensate + rollback
                var decremented = new List<(int productId, int qty)>();
                foreach (var it in req.Items)
                {
                    var ok = await _productClient.DecrementStockAsync(it.ProductId, it.Quantity, token);
                    if (!ok)
                    {
                        // compensate ones already decremented
                        foreach (var d in decremented)
                            await _productClient.IncrementStockAsync(d.productId, d.qty, token);

                        // remove order
                        _db.OrderItems.RemoveRange(order.Items);
                        _db.Orders.Remove(order);
                        await _db.SaveChangesAsync();
                        await tx.RollbackAsync();
                        return BadRequest($"Failed to reserve stock for product {it.ProductId}");
                    }
                    decremented.Add((it.ProductId, it.Quantity));
                }

                await tx.CommitAsync();
                return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string newStatus)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();
            order.Status = newStatus;
            order.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) return NotFound();
            _db.OrderItems.RemoveRange(order.Items);
            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
