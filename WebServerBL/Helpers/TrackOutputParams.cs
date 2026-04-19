namespace WebServerBL.Helpers
{
    public class TrackOutputParams : PaginationParams
    {
        public int? LineId { get; set; }
        public int? ClusterId { get; set; }
        public DateTime? Date { get; set; }
        public string? Language { get; set; } = "vi";
        public List<int>? FilterByLineIds { get; set; } = new List<int>();
    }
}
