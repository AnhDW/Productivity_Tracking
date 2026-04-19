namespace WebServerBL.Entities
{
    public class TimeColumn
    {
        public long Id { get; set; }
        public int LineId { get; set; }
        public string NameColumn { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int TimeOff {  get; set; }
        public bool Mo { get; set; }
        public bool Tu { get; set; }
        public bool We { get; set; }
        public bool Th { get; set; }
        public bool Fr { get; set; }
        public bool Sa { get; set; }
        public bool Su { get; set; }
        public int? NumberOfSeconds { get; set; }
        public Line Line { get; set; }
    }
}
