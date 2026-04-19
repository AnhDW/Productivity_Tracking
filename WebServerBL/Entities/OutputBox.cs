namespace WebServerBL.Entities
{
    public class OutputBox
    {
        public required string DeviceCode { get; set; }
        public int ButtonValueIncreases { get; set; }
        public int ButtonValueDecreases { get; set; }
        public int? LineId { get; set; }
        public string Name { get; set; }
        public string? EnglishName { get; set; }
        public Line? Line { get; set; }
    }
}
