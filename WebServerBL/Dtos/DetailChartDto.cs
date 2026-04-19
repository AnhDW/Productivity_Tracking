namespace WebServerBL.Dtos
{
    public class DetailChartDto
    {
        public int Label { get; set; }
        public string Name { get; set; }
        public string DetailCode { get; set; }
        public string BackgroundColor { get; set; }
        public string BorderColor { get; set; }
        public int? TargetOutput { get; set; }
        public double? ActualOutput { get; set; }
        public double? ActualSeconds { get; set; }
    }
}
