namespace ReportingService.Dtos
{
    public class CreateProductReportRequest
    {
        public int ProductId { get; set; }
        // optional: thời gian giới hạn, hoặc orderReportId
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int? OrderReportId { get; set; }
    }
}
