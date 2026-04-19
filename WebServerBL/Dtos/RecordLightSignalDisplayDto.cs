namespace WebServerBL.Dtos
{
    public class RecordLightSignalDisplayDto
    {
        public string DeviceIp { get; set; }
        public int LightSignalId { get; set; }
        public string ActionName { get; set; }
        public string ColorName { get; set; }
        public bool IsLight { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
