namespace WebServerBL.Entities
{
    public class Enterprise
    {
        public int Id { get; set; }
        public int? FactoryId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }
        public string? BackgroundColor { get; set; }
        public string? BorderColor { get; set; }

        public Factory? Factory { get; set; }
        public List<Line> Lines { get; set; } = new();
    }
}
