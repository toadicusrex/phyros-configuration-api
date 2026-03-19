using System.Net;
using Phyros.Logging;
using Phyros.Logging.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Phyros.Configuration.Api.ExceptionHandling;

// Source: https://www.infoworld.com/article/3712741/take-advantage-of-improved-exception-handling-in-aspnet-core.html
// Note on overriding ExceptionHandlerMiddleware:
// https://learn.microsoft.com/en-us/answers/questions/1618819/why-does-asp-net-core-log-an-unhandled-exception-w
public class GlobalExceptionHandler(IHostEnvironment hostEnvironment, ILogWriter logger) : IExceptionHandler
{
	private readonly IHostEnvironment _hostEnvironment = hostEnvironment;
	private const string ExceptionMessage = "An UNhandled exception has occurred while executing the request.";
	public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
	{
		logger.Log(LogEntry.Error(exception.Message, exception));

		var problemDetails = CreateProblemDetails(httpContext, exception);

		await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

		return true;
	}

	private ProblemDetails CreateProblemDetails(in HttpContext httpContext, in Exception exception)
	{
		httpContext.Response.ContentType = "application/json";
		switch (exception)
		{
			case NotImplementedException notImplementedException:
				httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
				break;
			default:
				httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
				break;
		}

		return new ProblemDetails
		{
			Status = (int)httpContext.Response.StatusCode,
			Type = exception.GetType().Name,
			Title = "An unexpected error occurred ☹️",
			Detail = exception.Message,
			Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
		};
	}
}
