namespace WebServerBL.Entities
{
    public class RecordLightSignal
    {
        public string DeviceIp { get; set; }
        public int LightSignalId { get; set; }
        public bool IsLight {  get; set; }
        public bool IsSound { get; set; }
        public DateTime CreateTime { get; set; }

        public LightBox LightBox { get; set; }
        public LightSignal LightSignal { get; set; }
    }
}
