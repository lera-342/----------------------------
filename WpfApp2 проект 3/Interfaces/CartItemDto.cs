namespace Interfaces
{
    public class CartItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public double LineTotal => Price * Quantity;
        public string ImagePath { get; set; }
        public string Type { get; set; }
        public double DiameterInner { get; set; }
    }
}