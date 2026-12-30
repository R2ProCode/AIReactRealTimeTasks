using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace AIReactRealTimeTasks.Data
{
    public class RealTimeTasksDataContextFactory : IDesignTimeDbContextFactory<RealTimeTasksDataContext>
    {
        public RealTimeTasksDataContext CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "AIReactRealTimeTasks.Web"))
                .AddJsonFile("appsettings.json")
                .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true)
                .Build();

            return new RealTimeTasksDataContext(config.GetConnectionString("ConStr"));
        }
    }
}
