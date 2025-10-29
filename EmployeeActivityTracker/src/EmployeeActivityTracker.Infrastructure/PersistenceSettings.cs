using Microsoft.EntityFrameworkCore;

namespace EmployeeActivityTracker.Infrastructure
{
    public class PersistenceSettings
    {
        public string ConnectionString { get; set; }
        public int CommandTimeout { get; set; } = 30; // Default command timeout in seconds

        public void Configure(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString)
                          .CommandTimeout(CommandTimeout);
        }
    }
}