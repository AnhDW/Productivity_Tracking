namespace WebServerBL.Dtos
{
    public class LightsSignalsHistoryDto
    {
        public long Id { get; set; }
        public string DeviceIp { get; set; }
        public int LightSignalId { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime LastTime { get; set; }
    }
}
