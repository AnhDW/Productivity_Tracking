namespace WebServerBL.Dtos
{
    public class ProductionPlanByTrackOutputDto
    {
        public long TrackOutputId { get; set; }
        public int OutputTheDayBefore { get; set; }
        public int StartOutput {  get; set; }
        public int TargetOutput {  get; set; }
    }
}
