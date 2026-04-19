namespace WebServerBL.Entities
{
    public class LightSignal
    {
        public int Id { get; set; }
        public string ColorName { get; set; }
        public string ActionName { get; set; }
        public string? Description { get; set; }

        public List<RecordLightSignal> RecordLightSignals { get; set; } = new();
        public List<LightsSignalsHistory> LightsSignalsHistories { get; set; } = new();
    }
}
