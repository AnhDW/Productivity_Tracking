namespace WebServerBL.Entities
{
    public class ButtonPressHistory
    {
        public long Id { get; set; }
        public long TrackOutputId { get; set; }
        public int Quantity { get; set; }
        public int Output { get; set; }
        public DateTime CreateTime { get; set; }

        public TrackOutput TrackOutput { get; set; }
    }
}
