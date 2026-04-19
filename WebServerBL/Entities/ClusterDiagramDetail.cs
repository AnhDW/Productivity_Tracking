namespace WebServerBL.Entities
{
    public class ClusterDiagramDetail
    {
        public long Id { get; set; }
        public int SerialNumber { get; set; }
        public long ClusterDiagramId { get; set; }
        public int DetailId { get; set; }
        public string? UserId { get; set; }
        public string? DeviceCode { get; set; }
        public int CountDown { get; set; }

        public Detail Detail { get; set; }
        public ClusterDiagram ClusterDiagram { get; set; }
    }
}
