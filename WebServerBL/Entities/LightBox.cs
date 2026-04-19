namespace WebServerBL.Entities
{
    public class LightBox
    {
        public required string IpDevice { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? ClusterId { get; set; }

        public Cluster Cluster { get; set; }
        public List<RecordLightSignal> RecordLightSignals { get; set; } = new();
        public List<LightsSignalsHistory> LightsSignalsHistories { get; set; } = new();
    }
}
