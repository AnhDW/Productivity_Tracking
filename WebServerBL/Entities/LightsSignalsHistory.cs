namespace WebServerBL.Entities
{
    public class LightsSignalsHistory
    {
        public long Id { get; set; }
        public string DeviceIp { get; set; }
        public int LightSignalId { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime LastTime { get; set; }

        public LightBox LightBox { get; set; }
        public LightSignal LightSignal { get; set; }
    }
}
