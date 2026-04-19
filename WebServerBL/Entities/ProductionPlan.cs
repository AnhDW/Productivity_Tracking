namespace WebServerBL.Entities
{
    public class ProductionPlan
    {
        public long TrackOutputId { get; set; }
        public int OrderId { get; set; }
        public int StartNumber { get; set; }
        public int EndNumber { get; set; }
        public int TargetOutput { get; set; }
        public int Output { get; set; }
        public int StartOutput { get; set; }
        public int OutputTheDayBefore { get; set; }
        public int Efficiency {  get; set; }
        public int TargetOfEfficiency { get; set; }
        public int SamOfEfficiency { get; set; }
        public bool IsManual { get; set; } = false;
        public TrackOutput TrackOutput { get; set; }
        public Order Order { get; set; }
    }
}
