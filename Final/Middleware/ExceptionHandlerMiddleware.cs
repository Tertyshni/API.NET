using FluentValidation;
namespace Carentix.Middleware;
public class ExceptionHandlerMiddleware(RequestDelegate next,ILogger<ExceptionHandlerMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch(Exception ex)
        {
            logger.LogError(ex,"Request failed");
            var(status,message)=ex 
            switch
            {
                ValidationException v=>(StatusCodes.Status400BadRequest,
                string.Join("; ",v.Errors.Select(e=>e.ErrorMessage))),
                UnauthorizedAccessException=>(StatusCodes.Status401Unauthorized,"Access denied."),
                KeyNotFoundException=>(StatusCodes.Status404NotFound,ex.Message),
                InvalidOperationException=>(StatusCodes.Status400BadRequest,ex.Message),
                _=>(StatusCodes.Status500InternalServerError,"An unexpected error occurred.")
            };
                context.Response.StatusCode=status;
                context.Response.ContentType="application/json";
                await context.Response.WriteAsJsonAsync(new{status,title=message,traceId=context.TraceIdentifier});
        }
    }
}
