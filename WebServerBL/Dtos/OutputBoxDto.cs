using WebServerBL.Entities;

namespace WebServerBL.Dtos
{
    public class OutputBoxDto
    {
        public required string DeviceCode { get; set; }
        public int ButtonValueIncreases { get; set; }
        public int ButtonValueDecreases { get; set; }
        public int? LineId { get; set; }
        public string Name { get; set; }
        public string? EnglishName { get; set; }
    }
}