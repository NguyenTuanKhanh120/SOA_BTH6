using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportingService.Data;
using ReportingService.Dtos;
using ReportingService.Models;
using ReportingService.Services;

namespace ReportingService.Controllers
{
    [ApiController]
    [Route("reports")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly ReportDbContext _db;
        private readonly IProductClient _productClient;
        private readonly IOrderClient _orderClient;

        public ReportsController(ReportDbContext db, IProductClient productClient, IOrderClient orderClient)
        {
            _db = db;
            _productClient = productClient;
            _orderClient = orderClient;
        }

        // PRODUCTS REPORTS
        [HttpGet("products")]
        public async Task<IActionResult> GetProductReports() => Ok(await _db.ProductReports.ToListAsync());

        [HttpGet("products/{id}")]
        public async Task<IActionResult> GetProductReport(int id)
        {
            var r = await _db.ProductReports.FindAsync(id);
            if (r == null) return NotFound();
            return Ok(r);
        }

        // Create product report by computing sales (example: query orders via OrderService)
        [HttpPost("products")]
        public async Task<IActionResult> CreateProductReport([FromBody] CreateProductReportRequest req)
        {

            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            var token = authHeader?.StartsWith("Bearer ") == true ? authHeader!["Bearer ".Length..] : null;


            var prod = await _productClient.GetProductAsync(req.ProductId, token);
            if (prod == null) return BadRequest($"Product {req.ProductId} not found.");

            int totalSold = 0;
            decimal revenue = 0m;
            decimal cost = 0m;
            decimal assumedCostPerUnit = 0m; // ideally ProductService returns cost or you have a cost table

            // Example: if product.Price available and we don't know cost, cost = price * 0.7 for demo.
            assumedCostPerUnit = prod.Price * 0.7m;

            var report = new ProductReport
            {
                ProductId = prod.Id,
                TotalSold = totalSold,
                Revenue = revenue,
                Cost = cost,
                Profit = revenue - cost
            };

            _db.ProductReports.Add(report);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProductReport), new { id = report.Id }, report);
        }

        [HttpDelete("products/{id}")]
        public async Task<IActionResult> DeleteProductReport(int id)
        {
            var r = await _db.ProductReports.FindAsync(id);
            if (r == null) return NotFound();
            _db.ProductReports.Remove(r);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // ORDERS REPORTS
        [HttpGet("orders")]
        public async Task<IActionResult> GetOrderReports() => Ok(await _db.OrderReports.ToListAsync());

        [HttpGet("orders/{id}")]
        public async Task<IActionResult> GetOrderReport(int id)
        {
            var r = await _db.OrderReports.FindAsync(id);
            if (r == null) return NotFound();
            return Ok(r);
        }

        [HttpPost("orders")]
        public async Task<IActionResult> CreateOrderReport([FromBody] CreateOrderReportRequest req)
        {
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            var token = authHeader?.StartsWith("Bearer ") == true ? authHeader!["Bearer ".Length..] : null;

            var order = await _orderClient.GetOrderAsync(req.OrderId, token);
            if (order == null) return BadRequest($"Order {req.OrderId} not found.");

            // compute totals: revenue = order.TotalAmount (or sum of items), cost = sum of unit cost (requires cost data)
            decimal totalRevenue = order.TotalAmount;
            decimal totalCost = 0m;
            // If OrderDto.Items has UnitPrice and we know cost ratio, compute:
            foreach (var it in order.Items)
            {
                // assume cost = 70% of unit price for demo (replace by real cost from ProductService)
                totalCost += it.UnitPrice * it.Quantity * 0.7m;
            }
            var totalProfit = totalRevenue - totalCost;

            var rep = new OrderReport
            {
                OrderId = order.Id,
                TotalRevenue = totalRevenue,
                TotalCost = totalCost,
                TotalProfit = totalProfit
            };

            _db.OrderReports.Add(rep);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOrderReport), new { id = rep.Id }, rep);
        }

        [HttpDelete("orders/{id}")]
        public async Task<IActionResult> DeleteOrderReport(int id)
        {
            var r = await _db.OrderReports.FindAsync(id);
            if (r == null) return NotFound();
            _db.OrderReports.Remove(r);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
