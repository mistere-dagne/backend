namespace AddisEats.Api.Middleware;

public class CorrelationIdMiddleware
{
    // Holds the next middleware in the HTTP request pipeline.
    private readonly RequestDelegate _next;

    // Allows this middleware to write structured log entries.
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    // ASP.NET Core provides the next middleware and logger through dependency injection.
    public CorrelationIdMiddleware(
        RequestDelegate next,
        ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // ASP.NET Core calls this method for each HTTP request.
    public async Task InvokeAsync(HttpContext context)  //  InvokeAsync:*is a basic convention, shows that its a middleware
    {
        // Try to read the correlation ID supplied by the client.
        var correlationId =
            context.Request.Headers["X-Correlation-Id"].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(correlationId))   // if the client did not provide one, -> generate a new ID
        {
            correlationId = Guid.NewGuid().ToString("N");
            // *Guid = globally unique identifier. -built-in asp.net (value type?) - generates random string with hyphens ?
            // use ToString("N") : to remove anything that is not a string ? -> It formats the GUID without hyphens
        }

        context.TraceIdentifier = correlationId;    // Store the ID in the request's trace identifier (: a key/property in context - identifying the current HTTP request)

        // Return the ID in the response header so the client can reference it.
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        // Add the correlation ID to log entries  
        using (_logger.BeginScope(  // * BeginScope - used to add new log?
            new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId, //set as a dictionary in the logger 

                ["Path"] = context.Request.Path.Value!  // Add the correlation ID and request path to the logging scope.
                // btw ! is the null-forgiving operator - says ' I know this value is not null here; don't give me a nullable warning '

            // thus OrderService does not need to receive HttpContext or manually retrieve the correlation ID. -> the logging scope supplies the request context.
            }))
        {
            await _next(context);   // call z next middleware
        }
    }

    /* thus what it does is: 
        if there is correlation id in the request- yay we'll take it , 
        if not we'll create new guid and store, 
        then go to context.TraceIdentifier and put the correlation id , 
        then also in the response header - put as a value 
    */
}
