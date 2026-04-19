namespace WebServerBL.Dtos
{
    public class LineDto
    {
        public int Id { get; set; }
        public int SerialNumber { get; set; }
        public required string Name { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }
        public string? BackgroundColor { get; set; }
        public string? BorderColor { get; set; }
        public int? NumberOfClusters { get; set; }
        public int? EnterpriseId { get; set; }

    }
}
