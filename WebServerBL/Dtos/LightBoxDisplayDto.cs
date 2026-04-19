namespace WebServerBL.Dtos
{
    public class LightBoxDisplayDto
    {
        public required string IpDevice { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int LineSerialNumber { get; set; }
        public int ClusterSerialNumber { get; set; }
        public string LineName { get; set; }
        public string ClusterName { get; set; }
        public List<RecordLightSignalDisplayDto> RecordLightSignalDisplay { get; set; } = new();
    }
}
