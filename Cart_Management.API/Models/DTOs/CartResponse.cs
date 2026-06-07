namespace Cart_Management.API.Models.DTOs
{
    public class CartResponse
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public List<CartItemResponse> Items { get; set; } = new();
        public decimal Total { get; set; }
        public List<VoucherResponse> AppliedVouchers { get; set; } = new();
    }
}
