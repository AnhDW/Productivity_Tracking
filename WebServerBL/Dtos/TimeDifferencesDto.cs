namespace WebServerBL.Dtos
{
    public class TimeDifferencesDto
    {
        public long ButtunPressHistoryId { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime? PreviousCreateTime { get; set; }
        public double? TimeDifferenceInSeconds { get; set; }

    }
}
