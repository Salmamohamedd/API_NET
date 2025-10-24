namespace Domain.Entities.BasketModule
{
    public class BasketItem
    {
        // Product in basket
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string PictureUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
