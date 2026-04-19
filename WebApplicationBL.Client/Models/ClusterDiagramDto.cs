namespace WebApplicationBL.Client.Models
{
    public class ClusterDiagramDto
    {
        public long Id { get; set; }
        public int ClusterId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool IsChoose { get; set; } = false;
    }
}
