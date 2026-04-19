namespace WebServerBL.Dtos
{
    public class ClusterDiagramDetailDto
    {
        public long Id { get; set; }
        public int SerialNumber { get; set; }
        public long ClusterDiagramId { get; set; }
        public int DetailId { get; set; }
        public string? UserId { get; set; }
        public string? DeviceCode { get; set; }
        public int CountDown { get; set; }
    }
}
