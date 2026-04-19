namespace WebServerBL.Dtos
{
    public class LightsSignalsHistoryDisplayDto
    {
        public int LineId { get; set; }
        public int ClusterId { get; set; }
        public string LineName { get; set; }
        public string ClusterName { get; set; }
        public string ActionName { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime LastTime { get; set; }
    }
}
