using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace EmployeeActivityTracker.Agent.Services
{
    public class ActivityCollector
    {
        private readonly List<ActivityRecord> _activityRecords;

        public ActivityCollector()
        {
            _activityRecords = new List<ActivityRecord>();
        }

        public void RecordLogin(string userId)
        {
            var record = new ActivityRecord
            {
                UserId = userId,
                ActivityType = "Login",
                Timestamp = DateTime.UtcNow
            };
            _activityRecords.Add(record);
        }

        public void RecordLogout(string userId)
        {
            var record = new ActivityRecord
            {
                UserId = userId,
                ActivityType = "Logout",
                Timestamp = DateTime.UtcNow
            };
            _activityRecords.Add(record);
        }

        public void RecordIdleTime(string userId, TimeSpan idleDuration)
        {
            var record = new ActivityRecord
            {
                UserId = userId,
                ActivityType = "Idle",
                Timestamp = DateTime.UtcNow,
                Duration = idleDuration
            };
            _activityRecords.Add(record);
        }

        public void RecordScreenLock(string userId)
        {
            var record = new ActivityRecord
            {
                UserId = userId,
                ActivityType = "Screen Lock",
                Timestamp = DateTime.UtcNow
            };
            _activityRecords.Add(record);
        }

        public void RecordScreenUnlock(string userId)
        {
            var record = new ActivityRecord
            {
                UserId = userId,
                ActivityType = "Screen Unlock",
                Timestamp = DateTime.UtcNow
            };
            _activityRecords.Add(record);
        }

        public async Task<List<ActivityRecord>> GetActivityRecordsAsync()
        {
            return await Task.FromResult(_activityRecords);
        }
    }

    public class ActivityRecord
    {
        public string UserId { get; set; }
        public string ActivityType { get; set; }
        public DateTime Timestamp { get; set; }
        public TimeSpan? Duration { get; set; }
    }
}