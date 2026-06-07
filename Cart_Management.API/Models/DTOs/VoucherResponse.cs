namespace Cart_Management.API.Models.DTOs
{
    public class VoucherResponse
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal DiscountAmount { get; set; }
        public Guid? SellerId { get; set; }
    }
}
