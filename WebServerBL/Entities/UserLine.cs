namespace WebServerBL.Entities
{
    public class UserLine
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int LineId { get; set; }

        public ApplicationUser User { get; set; }
        public Line Line { get; set; }
    }
}
