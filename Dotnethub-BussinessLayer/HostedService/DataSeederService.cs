using Dotnethub_DataAccessLayer.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;

namespace Dotnethub_BussinessLayer.HostedService
{
    public class DataSeederService(IConfiguration configuration) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            // MongoDB configuration
            var connectionString =
                configuration["MongoDb:ConnnectionURI"];

            var databaseName =
                configuration["MongoDb:DatabaseName"];

            // Create MongoDB connection
            var client = new MongoClient(connectionString);

            var database = client.GetDatabase(databaseName);

            // Seed administrator data
            await DataSeed.SeedUserDataAsync(database);
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
