namespace WebServerBL.Entities
{
    public class ColorOfProportion
    {
        public int Id { get; set; }
        public double StartingRate { get; set; }
        public double EndingRate { get; set; }
        public string? ColorCode { get; set; }
        public bool IsPing { get; set; } = false;
        public string PingType { get; set; } = string.Empty;
    }
}
