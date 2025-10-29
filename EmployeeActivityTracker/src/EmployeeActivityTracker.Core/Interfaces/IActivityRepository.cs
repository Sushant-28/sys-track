namespace EmployeeActivityTracker.Core.Interfaces
{
    public interface IActivityRepository
    {
        void AddActivityRecord(ActivityRecord activityRecord);
        IEnumerable<ActivityRecord> GetActivityRecordsByEmployeeId(int employeeId);
        IEnumerable<ActivityRecord> GetAllActivityRecords();
        ActivityRecord GetActivityRecordById(int id);
        void UpdateActivityRecord(ActivityRecord activityRecord);
        void DeleteActivityRecord(int id);
    }
}