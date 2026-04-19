namespace WebServerBL.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Code { get; set; }
        public int Quantity { get; set; }
        public int NumberOfCompletes { get; set; }
        public double TotalPrice { get; set; }
        public double Revenues {  get; set; }
        public int StartNumber { get; set; }
        public int EndNumber { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int? CustomerId { get; set; }

        public Product Product { get; set; }
        public Customer? Customer { get; set; }
        public List<ProductionPlan> ProductionPlans { get; set; } = new();
    }
}
