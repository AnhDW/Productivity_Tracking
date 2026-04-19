namespace WebServerBL.Entities
{
    public class Worker
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string FullName { get; set; }
        public List<TrackOutput> TrackOutputs { get; set; } = new();
    }
}
