namespace WebServerBL.Entities
{
    public class Feedback
    {
        public long Id { get; set; }
        public long TrackOutputId { get; set; }
        public string UserId { get; set; }
        public string Content { get; set; }
        public string? FileUrl { get; set; }
        public DateTime CreateTime { get; set; }

        public TrackOutput TrackOutput { get; set; }
        public ApplicationUser User { get; set; }
    }
}
