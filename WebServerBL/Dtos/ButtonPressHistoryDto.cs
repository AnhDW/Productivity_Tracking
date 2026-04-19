namespace WebServerBL.Dtos
{
    public class ButtonPressHistoryDto
    {
        public long Id { get; set; }
        public long TrackOutputId { get; set; }
        public int Quantity { get; set; }
        public int Output { get; set; }
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }
}
