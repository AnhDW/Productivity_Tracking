namespace WebServerBL.Entities
{
    public class Cache
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public DateTime ExpirationTime { get; set; }
    }
}
