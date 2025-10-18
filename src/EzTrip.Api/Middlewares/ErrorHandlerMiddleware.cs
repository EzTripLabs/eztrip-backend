namespace EzTrip.Api.Middlewares;

public class ErrorHandlerMiddleware
{
	private readonly RequestDelegate next;
	private readonly ILogger<ErrorHandlerMiddleware> log;

	public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> log)
	{
		this.next = next;
		this.log = log;
	}

	public async Task Invoke(HttpContext ctx)
	{
		try
		{
			await next(ctx).ConfigureAwait(false);
		}
		catch (Exception ex)
		{
			log.LogError(ex, "InternalServerError");
			ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
			await ctx.Response.WriteAsJsonAsync(new
			{
				type = "InternalServerError",
				title = "An internal error occurred. Try again later.",
			}).ConfigureAwait(false);
		}
	}
}

