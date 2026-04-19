namespace WebServerBL.Entities
{
    public class Cluster
    {
        public int Id { get; set; }
        public int SerialNumber { get; set; }
        public int LineId { get; set; }
        public required string ClusterCode { get; set; }
        public required string Name { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }
        public string? LightBoxIp { get; set; }

        public Line Line { get; set; }
        public List<LightBox> LightBoxes { get; set; } = new();
        public List<ClusterDiagram> ClusterDiagrams { get; set; } = new();
        public List<TrackOutput> TrackOutputs { get; set; } = new();
    }
}
