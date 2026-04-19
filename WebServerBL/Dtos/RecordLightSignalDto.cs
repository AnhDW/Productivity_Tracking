namespace WebServerBL.Dtos
{
    public class RecordLightSignalDto
    {
        public string DeviceIp { get; set; }
        public int LightSignalId { get; set; }
        public bool IsLight { get; set; }
        public bool IsSound { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
