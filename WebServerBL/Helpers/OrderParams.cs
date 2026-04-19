namespace WebServerBL.Helpers
{
    public class OrderParams : PaginationParams
    {
        public int? ProductId { get; set; }
        public string? ProductCode { get; set; }
    }
}
