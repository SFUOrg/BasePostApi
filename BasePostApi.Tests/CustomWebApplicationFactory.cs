using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Data.Sqlite;
using BasePostApi.Data;

namespace BasePostApi.Tests
{
    public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        private readonly SqliteConnection _connection;

        public CustomWebApplicationFactory()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing")
                   .ConfigureServices(services =>
                   {
                       // Remove the existing DbContext registration to replace with test configuration
                       var descriptor = services.SingleOrDefault(
                           d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                       if (descriptor != null)
                       {
                           services.Remove(descriptor);
                       }

                       // Add DbContext with shared in-memory SQLite connection for testing
                       services.AddDbContext<AppDbContext>(options =>
                       {
                           options.UseSqlite(_connection);
                       });
                   })
                   .UseDefaultServiceProvider((context, options) =>
                   {
                       options.ValidateScopes = false; // Disable scope validation during tests
                   });
        }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            var host = base.CreateHost(builder);

            // Create the database schema for the shared in-memory database
            using var scope = host.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            return host;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _connection?.Close();
                _connection?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}