namespace WebServerBL.Helpers
{
    public class TimeColumnParams : PaginationParams
    {
        public int? LineId { get; set; }
        public int? Week { get; set; }
        public int? Year { get; set; }
        public DateOnly? Date {  get; set; }
        public string? Language { get; set; } = "vi";
    }
}
