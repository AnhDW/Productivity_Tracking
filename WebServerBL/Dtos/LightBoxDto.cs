namespace WebServerBL.Dtos
{
    public class LightBoxDto
    {
        public required string IpDevice { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? ClusterId { get; set; }
        public bool? IsActive { get; set; }
    }
}
