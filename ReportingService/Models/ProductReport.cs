using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportingService.Models
{
    public class ProductReport
    {
        [Key]
        public int Id { get; set; }

        public int OrderReportId { get; set; } // optional liên kết
        public int ProductId { get; set; }
        public int TotalSold { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Revenue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Profit { get; set; }
    }
}
