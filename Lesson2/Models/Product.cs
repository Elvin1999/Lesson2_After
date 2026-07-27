namespace Lesson2.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }=String.Empty;
        public string? Category { get; set; } = String.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; }
    }
}
