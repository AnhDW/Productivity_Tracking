namespace WebServerBL.Entities
{
    public class Line
    {
        public int Id { get; set; }
        public int SerialNumber { get; set; }
        public required string Name { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }
        public string? BackgroundColor { get; set; }
        public string? BorderColor { get; set; }
        public int? EnterpriseId { get; set; }

        public List<Cluster> Clusters { get; set; } = new();
        public List<ApplicationUser> Users { get; set; } = new();
        public List<UserLine> UserLines { get; set; } = new();
        public List<OutputBox> OutputBoxes { get; set; } = new();
        public List<TimeColumn> TimeColumns { get; set; } = new();

        public Enterprise? Enterprise { get; set; }
    }
}
