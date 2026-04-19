namespace WebServerBL.Entities
{
    public class Factory
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }
        public string? BackgroundColor { get; set; }
        public string? BorderColor { get; set; }

        public List<Enterprise> Enterprises { get; set; } = new();
    }
}
