using Microsoft.AspNetCore.Mvc;
using EmployeeActivityTracker.Core.Interfaces;
using EmployeeActivityTracker.Core.Models;
using EmployeeActivityTracker.Api.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace EmployeeActivityTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivitiesController : ControllerBase
    {
        private readonly IActivityRepository _activityRepository;

        public ActivitiesController(IActivityRepository activityRepository)
        {
            _activityRepository = activityRepository;
        }

        [HttpPost]
        public async Task<IActionResult> RecordActivity([FromBody] ActivityDto activityDto)
        {
            if (activityDto == null)
            {
                return BadRequest("Activity data is required.");
            }

            var activityRecord = new ActivityRecord
            {
                UserId = activityDto.UserId,
                ActivityType = activityDto.ActivityType,
                Timestamp = activityDto.Timestamp,
                GeoCoordinates = activityDto.GeoCoordinates,
                IdleTime = activityDto.IdleTime
            };

            await _activityRepository.AddActivityRecordAsync(activityRecord);
            return CreatedAtAction(nameof(GetActivityById), new { id = activityRecord.Id }, activityRecord);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ActivityRecord>> GetActivityById(int id)
        {
            var activityRecord = await _activityRepository.GetActivityRecordByIdAsync(id);
            if (activityRecord == null)
            {
                return NotFound();
            }
            return Ok(activityRecord);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActivityRecord>>> GetAllActivities()
        {
            var activities = await _activityRepository.GetAllActivityRecordsAsync();
            return Ok(activities);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActivity(int id)
        {
            var activityRecord = await _activityRepository.GetActivityRecordByIdAsync(id);
            if (activityRecord == null)
            {
                return NotFound();
            }

            await _activityRepository.DeleteActivityRecordAsync(id);
            return NoContent();
        }
    }
}