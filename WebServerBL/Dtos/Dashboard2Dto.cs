namespace WebServerBL.Dtos
{
    public class Dashboard2Dto
    {
        public string Id { get; set; }
        public int LineCode { get; set; }
        public string LineName { get; set; }
        public string ClusterCode { get; set; }
        public string ClusterName { get; set; }
        public long TrackOutputId { get; set; }
        public string OrderCode { get; set; }
        public string TimeFrame { get; set; }
        public int? WorkerId { get; set; }
        public string WorkerCode { get; set; }
        public string WorkerName { get; set; }
        public string DetailName { get; set; }
        public int Target { get; set; }
        public int NumberOperation { get; set; }
        public int Actual { get; set; }
        public int TargetSAM { get; set; }
        public int ActualSAM { get; set; }
        public DateTime Date { get; set; }

    }
}
