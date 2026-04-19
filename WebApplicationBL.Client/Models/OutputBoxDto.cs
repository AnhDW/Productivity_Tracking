namespace WebApplicationBL.Client.Models
{
    public class OutputBoxDto
    {
        public required string DeviceCode { get; set; }
        public int ButtonValueIncreases { get; set; }
        public int ButtonValueDecreases { get; set; }
    }
}
