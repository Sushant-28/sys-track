public class ActivityRecord
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime LoginTime { get; set; }
    public DateTime LogoutTime { get; set; }
    public DateTime ScreenLockTime { get; set; }
    public DateTime ScreenUnlockTime { get; set; }
    public TimeSpan IdleTime { get; set; }
    public string GeoCoordinates { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}