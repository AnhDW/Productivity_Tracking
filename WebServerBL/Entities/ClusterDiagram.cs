namespace WebServerBL.Entities
{
    public class ClusterDiagram
    {
        public long Id { get; set; }
        public int ClusterId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool IsChoose { get; set; }

        public Cluster Cluster { get; set; }
        public List<ClusterDiagramDetail> ClusterDiagramDetails { get; set; } = new();
        public List<TrackOutput> TrackOutputs { get; set; }
    }
}
