using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EmployeeActivityTracker.Core.Interfaces;
using EmployeeActivityTracker.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeActivityTracker.Infrastructure.Repositories
{
    public class ActivityRepository : IActivityRepository
    {
        private readonly ApplicationDbContext _context;

        public ActivityRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ActivityRecord> AddActivityRecord(ActivityRecord activityRecord)
        {
            await _context.ActivityRecords.AddAsync(activityRecord);
            await _context.SaveChangesAsync();
            return activityRecord;
        }

        public async Task<IEnumerable<ActivityRecord>> GetAllActivityRecords()
        {
            return await _context.ActivityRecords.ToListAsync();
        }

        public async Task<ActivityRecord> GetActivityRecordById(Guid id)
        {
            return await _context.ActivityRecords.FindAsync(id);
        }

        public async Task<ActivityRecord> UpdateActivityRecord(ActivityRecord activityRecord)
        {
            _context.ActivityRecords.Update(activityRecord);
            await _context.SaveChangesAsync();
            return activityRecord;
        }

        public async Task DeleteActivityRecord(Guid id)
        {
            var activityRecord = await _context.ActivityRecords.FindAsync(id);
            if (activityRecord != null)
            {
                _context.ActivityRecords.Remove(activityRecord);
                await _context.SaveChangesAsync();
            }
        }
    }
}