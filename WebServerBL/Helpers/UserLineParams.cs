namespace WebServerBL.Helpers
{
    public class UserLineParams : PaginationParams
    {
        public string? UserId { get; set; }
        public int? LineId { get; set; }
    }
}
