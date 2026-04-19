using Microsoft.AspNetCore.Identity;

namespace WebServerBL.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string UserCode { get; set; }
        public string FullName { get; set; }
        public string? AvatarUrl { get; set; }
        public string? QRCode { get; set; }
        public int? LineId { get; set; }
        public int NumberOfSeconds {  get; set; } = 5;

        public Line? Line { get; set; }
        public List<UserLine> UserLines { get; set; } = new List<UserLine>();
        public List<Feedback> Feedbacks { get; set; } = new();
        public List<TrackOutput> TrackOutputs { get; set; } = new();
    }
}
