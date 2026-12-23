using EngineeringPMS.Infrastructure.Data;
using EngineeringPMS.Presentation.Configuration;
using Microsoft.EntityFrameworkCore.Design;

namespace EngineeringPMS.Presentation.Factory
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            // Build configuration
            return new ApplicationDbContext(AppConfig.Build());

        }   
        
    }
    
}
