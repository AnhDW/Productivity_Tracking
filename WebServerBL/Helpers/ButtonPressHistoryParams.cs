namespace WebServerBL.Helpers
{
    public class ButtonPressHistoryParams : PaginationParams
    {
        public long? TrackOutId { get; set; }
        public DateTime? Date { get; set; }
    }
}
