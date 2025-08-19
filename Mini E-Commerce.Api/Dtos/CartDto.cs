namespace Mini_E_Commerce.Api.Dtos
{
    public class CartDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string? Message { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public decimal TotalPrice
        {
            get
            {
                return Items.Sum(item => item.Price * item.Quantity);
            }
        }
    }
}
