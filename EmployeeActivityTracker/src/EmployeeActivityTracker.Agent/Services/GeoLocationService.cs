using System;
using System.Device.Location;
using System.Threading.Tasks;

namespace EmployeeActivityTracker.Agent.Services
{
    public class GeoLocationService
    {
        private readonly GeoCoordinateWatcher _watcher;

        public GeoLocationService()
        {
            _watcher = new GeoCoordinateWatcher(GeoPositionAccuracy.Default)
            {
                MovementThreshold = 100 // Set movement threshold to 100 meters
            };
        }

        public async Task<GeoCoordinate> GetCurrentLocationAsync()
        {
            var tcs = new TaskCompletionSource<GeoCoordinate>();

            _watcher.PositionChanged += (sender, e) =>
            {
                tcs.SetResult(e.Position.Location);
                _watcher.Stop();
            };

            _watcher.Start();

            // Wait for the position to be updated
            return await tcs.Task;
        }
    }
}