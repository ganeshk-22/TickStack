using System;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace TickStack.Functions;

public class OverdueTaskProcessor
{
    private readonly ILogger _logger;
    private readonly IConfiguration _configuration;

    public OverdueTaskProcessor(ILoggerFactory loggerFactory, IConfiguration configuration)
    {
        _logger = loggerFactory.CreateLogger<OverdueTaskProcessor>();
        _configuration = configuration;
    }

    [Function("OverdueTaskProcessor")]
    public async Task Run([TimerTrigger("0 */5 * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation("OverdueTaskProcessor started at {Time}",
           DateTime.UtcNow);

        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            _logger.LogError("Azure SQL connection string is missing.");
            return;
        }

        await using var connection = new SqlConnection(connectionString);
        connection.ConnectionString += ";Connect Timeout=60;";
        await connection.OpenAsync();

        _logger.LogInformation("Successfully connected to TickStackDb.");

        const string query = """
            SELECT Id, Title, DueDate, Status
            from Tasks 
            Where DueDate<GETUTCDATE() and STATUS <>3
            order by DueDate;
            """;
        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var overdueCount = 0;
        while (await reader.ReadAsync())
        {
            overdueCount++;

            var id = reader.GetInt32(0);
            var title = reader.GetString(1);
            var dueDate = reader.GetDateTime(2);
            var status = reader.GetInt32(3);

            _logger.LogWarning("Overdue Task: Id={TaskId}, Title={Title}, DueDate={DueDate}, Status={Status}",
                id,title,dueDate,status);
        }

        _logger.LogInformation("OverdueTaskProcessor found {OverdueCount} overdue tasks.",overdueCount);
    }
}