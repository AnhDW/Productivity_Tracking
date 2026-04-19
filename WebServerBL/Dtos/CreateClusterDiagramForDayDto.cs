namespace WebServerBL.Dtos
{
    public class CreateClusterDiagramForDayDto
    {
        public int ClusterId { get; set; }
        public List<int> DetailIds { get; set; } = new List<int>();
    }
}
