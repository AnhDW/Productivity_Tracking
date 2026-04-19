namespace WebServerBL.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public int? CategoryId { get; set; }
        public string ProductCode { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }

        public Category? Category { get; set; }
        public List<Order> Orders { get; set; } = new();
    }
}
