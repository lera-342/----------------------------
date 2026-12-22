namespace Interfaces
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public string ImagePath { get; set; }
        public string? ImagePathTop { get; set; }
        public string Type { get; set; }
        public double RecomDiameter { get; set; }
        public bool IsAvailable { get; set; } = true;
        public double DiameterInner { get; set; } 
    }
}