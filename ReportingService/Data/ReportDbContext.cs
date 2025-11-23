using Microsoft.EntityFrameworkCore;
using ReportingService.Models;
using System.Collections.Generic;

namespace ReportingService.Data
{
    public class ReportDbContext : DbContext
    {
        public ReportDbContext(DbContextOptions<ReportDbContext> options) : base(options) { }

        public DbSet<ProductReport> ProductReports { get; set; } = null!;
        public DbSet<OrderReport> OrderReports { get; set; } = null!;
    }
}
