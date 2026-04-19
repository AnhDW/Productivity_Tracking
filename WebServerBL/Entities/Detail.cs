namespace WebServerBL.Entities
{
    public class Detail
    {
        public int Id { get; set; }
        public string? DetailCode { get; set; }
        public required string Name { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }
        public string? BackgroundColor { get; set; }
        public string? BorderColor { get; set; }

        public List<ClusterDiagramDetail> ClusterDiagramDetails { get; set; } = new();
        public List<TrackOutput> TrackOutputs { get; set; } = new();
    }
}
