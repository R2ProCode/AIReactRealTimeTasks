using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AIReactRealTimeTasks.Web;

public sealed class ExceptionLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionLoggingMiddleware> _logger;

    public ExceptionLoggingMiddleware(RequestDelegate next, ILogger<ExceptionLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Request.EnableBuffering();
        var requestBody = await ReadRequestBodyAsync(context.Request);

        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception,
                "Unhandled exception processing {RequestMethod} {RequestPath}. Request body: {RequestBody}",
                context.Request.Method,
                context.Request.Path,
                RedactSensitiveValues(requestBody));

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { message = "An unexpected error occurred." });
        }
    }

    private static async Task<string> ReadRequestBodyAsync(HttpRequest request)
    {
        if (request.ContentLength == 0 || request.Body.CanSeek == false)
        {
            return string.Empty;
        }

        request.Body.Position = 0;
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;
        return body;
    }

    private static string RedactSensitiveValues(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return body;
        }

        try
        {
            var node = JsonNode.Parse(body);
            RedactJsonNode(node);
            return node?.ToJsonString() ?? body;
        }
        catch (JsonException)
        {
            return body;
        }
    }

    private static void RedactJsonNode(JsonNode? node)
    {
        if (node is JsonObject jsonObject)
        {
            foreach (var property in jsonObject.ToList())
            {
                if (property.Key.Contains("password", StringComparison.OrdinalIgnoreCase) ||
                    property.Key.Contains("token", StringComparison.OrdinalIgnoreCase) ||
                    property.Key.Contains("secret", StringComparison.OrdinalIgnoreCase))
                {
                    jsonObject[property.Key] = "[REDACTED]";
                }
                else
                {
                    RedactJsonNode(property.Value);
                }
            }
        }
        else if (node is JsonArray jsonArray)
        {
            foreach (var item in jsonArray)
            {
                RedactJsonNode(item);
            }
        }
    }
}
