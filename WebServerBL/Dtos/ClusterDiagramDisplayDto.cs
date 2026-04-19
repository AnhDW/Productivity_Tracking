namespace WebServerBL.Dtos
{
    public class ClusterDiagramDisplayDto
    {
        public long Id { get; set; }
        public int ClusterId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool IsChoose { get; set; } = false;
        public ClusterDto Cluster { get; set; }
        public List<ClusterDiagramDetailDto> ClusterDiagramDetails { get; set; } = new List<ClusterDiagramDetailDto>();
    }
}
