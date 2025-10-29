public class ActivityDto
{
    public int Id { get; set; }
    public string ActivityType { get; set; }
    public DateTime Timestamp { get; set; }
    public string GeoCoordinates { get; set; }
    public TimeSpan IdleTime { get; set; }
    public DateTime LogOffTime { get; set; }
    public DateTime ScreenLockTime { get; set; }
}