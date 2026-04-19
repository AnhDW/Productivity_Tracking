namespace WebServerBL.Dtos
{
    public class UserDto
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string UserCode { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string? AvatarUrl { get; set; }
        public IList<string>? Roles { get; set; } = new List<string>();
        public string Position { get; set; } = " ";
        public int? LineCode { get; set; }
        public string? LineName { get; set; }
        public bool IsIn { get; set; }
        public int NumberOfSeconds { get; set; } = 0;

        public List<UserLineDto> UserLines { get; set; } = new();
    }
}
