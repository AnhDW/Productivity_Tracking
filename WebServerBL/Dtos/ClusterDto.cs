namespace WebServerBL.Dtos
{
    public class ClusterDto
    {
        public int Id { get; set; }
        public int SerialNumber { get; set; }
        public int LineId { get; set; }
        public string ClusterCode { get; set; }
        public string Name { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }
        public string? LightBoxIp { get; set; }
    }
}
