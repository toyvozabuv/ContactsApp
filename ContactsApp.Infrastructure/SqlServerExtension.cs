using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContactsApp.Infrastructure
{
    public static class SqlServerExtension
    {
        public static IServiceCollection AddSqlServer(
            this IServiceCollection services,
            IConfiguration configuration,
            string environment)
        {
            if (environment == "Test")
            {
                services.AddDbContext<SqlServerDbContext>(options =>
                    options.UseInMemoryDatabase("ContactsTestDb"));
            }
            else
            {
                services.AddDbContext<SqlServerDbContext>(options =>
                    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            }

            return services;
        }
    }
}
