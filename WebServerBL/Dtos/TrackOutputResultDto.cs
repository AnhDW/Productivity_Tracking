namespace WebServerBL.Dtos
{
    public class TrackOutputResultDto
    {
        public long Id { get; set; }
        public int SerialNumber { get; set; }
        public int ClusterId { get; set; }
        public string? UserId { get; set; }
        public int? WorkerId { get; set; }
        public long ClusterDiagramId { get; set; }
        public int DetailId { get; set; }
        public int StartNumber { get; set; }
        public int EndNumber { get; set; }
        public int NormOutput { get; set; }
        public int Output { get; set; }
        public int StartOutput { get; set; }
        public int CountDown { get; set; } = 0;
        public int SupplementOutput { get; set; } = 0;
        public DateTime Date { get; set; }
        public string DeviceIp { get; set; }
        public decimal? EmployeeQuantity { get; set; }
        public ClusterDto Cluster { get; set; }
        public DetailDto Detail { get; set; }
    }
}
