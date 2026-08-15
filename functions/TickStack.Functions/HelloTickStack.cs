using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TickStack.Functions;

public class HelloTickStack
{
    private readonly ILogger<HelloTickStack> _logger;

    public HelloTickStack(ILogger<HelloTickStack> logger)
    {
        _logger = logger;
    }

    [Function("HelloTickStack")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult(new
        {
            message = "Hello from TickStack Azure Functions!",
            timestamp = DateTime.UtcNow
        });
    }
}
