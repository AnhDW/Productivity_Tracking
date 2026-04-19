namespace WebServerBL.Dtos
{
    public class EnterprisesByUserDto
    {
        public string UserId { get; set; }
        public List<int> EnterpriseIds { get; set; }
    }
}
