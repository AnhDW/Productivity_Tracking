namespace WebServerBL.Dtos
{
    public class OrderResultDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Code { get; set; }
        public int Quantity { get; set; }
        public int NumberOfCompletes { get; set; }
        public double TotalPrice { get; set; }
        public double Revenues { get; set; }
        public int StartNumber { get; set; }
        public int EndNumber { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int? CustomerId { get; set; }

        public ProductDto Product { get; set; }
        public List<ProductionPlanDto> ProductionPlans { get; set; } = new();
    }
}
