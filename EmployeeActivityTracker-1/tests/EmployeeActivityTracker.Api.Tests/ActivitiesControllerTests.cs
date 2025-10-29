using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using EmployeeActivityTracker.Api.Controllers;
using EmployeeActivityTracker.Api.DTOs;
using EmployeeActivityTracker.Api.Services;

namespace EmployeeActivityTracker.Api.Tests
{
    public class ActivitiesControllerTests
    {
        private readonly ActivitiesController _controller;
        private readonly Mock<IActivityService> _mockActivityService;

        public ActivitiesControllerTests()
        {
            _mockActivityService = new Mock<IActivityService>();
            _controller = new ActivitiesController(_mockActivityService.Object);
        }

        [Fact]
        public async Task GetActivities_ReturnsOkResult_WithListOfActivities()
        {
            // Arrange
            var activities = new List<ActivityDto>
            {
                new ActivityDto { Id = 1, ActivityType = "Login", Timestamp = DateTime.Now },
                new ActivityDto { Id = 2, ActivityType = "Logout", Timestamp = DateTime.Now }
            };
            _mockActivityService.Setup(service => service.GetAllActivitiesAsync()).ReturnsAsync(activities);

            // Act
            var result = await _controller.GetActivities();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnActivities = Assert.IsType<List<ActivityDto>>(okResult.Value);
            Assert.Equal(2, returnActivities.Count);
        }

        [Fact]
        public async Task RecordActivity_ReturnsCreatedResult_WhenActivityIsRecorded()
        {
            // Arrange
            var activityDto = new ActivityDto { ActivityType = "Login", Timestamp = DateTime.Now };
            _mockActivityService.Setup(service => service.RecordActivityAsync(activityDto)).ReturnsAsync(true);

            // Act
            var result = await _controller.RecordActivity(activityDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal("GetActivity", createdResult.ActionName);
        }

        [Fact]
        public async Task GetActivity_ReturnsNotFound_WhenActivityDoesNotExist()
        {
            // Arrange
            int activityId = 1;
            _mockActivityService.Setup(service => service.GetActivityByIdAsync(activityId)).ReturnsAsync((ActivityDto)null);

            // Act
            var result = await _controller.GetActivity(activityId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}