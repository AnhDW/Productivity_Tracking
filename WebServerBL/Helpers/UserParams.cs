namespace WebServerBL.Helpers
{
    public class UserParams : PaginationParams
    {
        public string? Code { get; set; }
        public string? FullName { get; set; }
    }
}
