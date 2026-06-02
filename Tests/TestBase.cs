using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ToDoManagerAPI.Models;
using ToDoManagerAPI.Services;

namespace ToDoManager.Tests
{
    public abstract class TestBase : IDisposable
    {
        private readonly SqliteConnection connection;
        protected readonly ToDoManagerDbContext dbContext;
        protected readonly IServiceProvider ServiceProvider;

        protected TestBase()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var configBuilder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true)
                    .AddEnvironmentVariables();

            var configuration = configBuilder.Build();

            var services = new ServiceCollection();

            services.AddDbContext<ToDoManagerDbContext>(options =>
                options.UseSqlite(connection));

            services.AddIdentityCore<APIUser>(options =>
            {
                configuration.GetSection("IdentityOptions").Bind(options);
            })
                .AddEntityFrameworkStores<ToDoManagerDbContext>();

            services.AddScoped<APIUserManager>();
            services.AddScoped<UserService>();
            services.AddScoped<ToDoItemValidationService>();
            services.AddScoped<ToDoService>();


            ServiceProvider = services.BuildServiceProvider();
            using var scope = ServiceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ToDoManagerDbContext>();
            db.Database.EnsureCreated();
        }

        public void Dispose()
        {
            dbContext?.Dispose();
            connection?.Dispose();

            if (ServiceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}
