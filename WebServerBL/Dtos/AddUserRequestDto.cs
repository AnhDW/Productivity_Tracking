namespace WebServerBL.Dtos
{
    public class AddUserRequestDto
    {
        public string? Code { get; set; }
        public string? FullName { get; set; }
        public string? RoleName { get; set; }
        public string? AvatarUrl { get; set; }
        public IFormFile? file { get; set; }
    }
}
