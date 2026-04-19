using Microsoft.AspNetCore.Http;

namespace WebServerBL.Dtos
{
    public class FeedbackDto
    {
        public long Id { get; set; }
        public long TrackOutputId { get; set; }
        public string UserId { get; set; }
        public string Content { get; set; }
        public string? FileUrl { get; set; }
        public DateTime CreateTime { get; set; }
        public IFormFile? File { get; set; }
    }
}
