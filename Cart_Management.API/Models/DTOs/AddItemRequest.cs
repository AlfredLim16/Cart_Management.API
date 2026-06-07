namespace Cart_Management.API.Models.DTOs
{
    public class AddItemRequest
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
