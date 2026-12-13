using System.Diagnostics;   // built in package , we use to use stopwatch and others?

namespace AddisEats.Api.Middleware;

public class RequestTimingMiddleware
{   
    // 2 readonly datas/ fields

    private readonly RequestDelegate _next;     // Holds the next middleware in the request pipeline. * middleware dont work without next
    private readonly ILogger<RequestTimingMiddleware> _logger;     // for logging on terminal/ write request timing information to the application logs

    // Constructor dependeny injection
    public RequestTimingMiddleware(
        RequestDelegate next,
        ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // a function that returns ntn, just works. *(tip) when creating async function use task 
    public async Task InvokeAsync(HttpContext context)  // httpcontext - is a c# class , where we get info about z request  
        // async task : "this operation/ might not finish its task immediately, so u  have to await it"
    {
        var stopwatch = Stopwatch.StartNew();  // built in  fun //timer starts and stored in a var 

        await _next(context);   // z middleware starts the time and goes to next middleware

        stopwatch.Stop();   // executes during reverse / when response comes , stop z timer

        var elapsedMilliseconds = stopwatch.ElapsedMilliseconds; // gets the time and stores on a var

        // then storing info on z logger
        var Loglevel = elapsedMilliseconds > 1000
            ? LogLevel.Warning  
            : LogLevel.Information; 
        // Use Warning for requests taking longer than 1000 ms, Otherwise, use Information.


        // Log the HTTP method, path, response status code, and duration.
        _logger.Log(   // Log fun
            Loglevel,  // passes loglevel
            "{Method} {Path} -> {Status} in {Ms}ms",    //
            // middleware finds info about the request form z context, samely when the request returns it passes through it
            context.Request.Method, // means: gives z method of z request
            context.Request.Path,
            context.Response.StatusCode,
            elapsedMilliseconds
            );
    }

    // prepared my middleware, now configure in to program cs

    /*
    what this middleware does:
        in swagger when i send a request, 
        till z server processes and return the request , 
        how much time it took - so i wanted for it to tell me , 
        so what it does is : it takes requests holds and starts timer , 
        when the response arrives , stops z timer and record z time 
        and sends it as the in header of z response / info
    */
}
