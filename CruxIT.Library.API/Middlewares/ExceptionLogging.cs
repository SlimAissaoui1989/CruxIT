using AutoMapper;
using CruxIT.Library.API.DTO;
using CruxIT.Library.API.Profiles;
using CruxIT.Library.Exceptions;
using CruxIT.Library.Loggings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CruxIT.Library.API.Middlewares
{
    public class ExceptionLogging
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionLogging> _logger;
        private readonly IWebHostEnvironment _env;

        public ExceptionLogging(RequestDelegate next, ILogger<ExceptionLogging> logger, IWebHostEnvironment env, IMapper mapper)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Enable request body buffering to allow seeking and rewinding
                context.Request.EnableBuffering();

                await _next(context); // Continue processing the request
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted || (_env.IsDevelopment() && ex is not CxException))
                {
                    var statusCode = context.Response.HasStarted
                        ? context.Response.StatusCode
                        : StatusCodes.Status500InternalServerError;
                    await LogExceptionAsync(context, ex, statusCode);
                    throw;
                }

                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            if (ex is CxException cxEx)
            {
                context.Response.StatusCode = (int?)cxEx.StatusCode ?? (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json";
                await LogExceptionAsync(context, ex, context.Response.StatusCode);

                if (!string.IsNullOrEmpty(cxEx.Message)
                    && !string.IsNullOrEmpty(cxEx.MessageResourceKey))
                {
                    CxExceptionResponse response = new MapperConfiguration(cfg => cfg.AddProfile<CxExceptionProfile>(), NullLoggerFactory.Instance).CreateMapper().Map<CxExceptionResponse>(cxEx);
                    await context.Response.WriteAsJsonAsync(response);
                }

                return;
            }

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "text/plain";
            await LogExceptionAsync(context, ex, context.Response.StatusCode);
            await context.Response.WriteAsync("An error occurred on the server");
        }

        private async Task LogExceptionAsync(HttpContext context, Exception exception, int statusCode)
        {
            var requestInfo = RequestLogging.FormatRequestInfo(context, statusCode);
            var requestBody = await ReadRequestBodyAsync(context.Request);
            var logger = new CxLogger(exception.TargetSite?.DeclaringType?.Name ?? nameof(ExceptionLogging));

            try
            {
                logger.LogError(exception,
                    "{RequestInfo}" +
                    "{NewLine}" +
                    "_______________________________________________________________________________" +
                    "{NewLine}" +
                    "{NewLine}" +
                    "Request Body: {RequestBody}" +
                    "{NewLine}" +
                    "_______________________________________________________________________________",
                    requestInfo, Environment.NewLine, Environment.NewLine, Environment.NewLine, requestBody, Environment.NewLine);
            }
            catch (Exception logException) when (logException is IOException or UnauthorizedAccessException)
            {
                _logger.LogError(logException, "Could not write exception details to the CxLogger file.");
            }
        }

        private static async Task<string> ReadRequestBodyAsync(HttpRequest request)
        {
            var body = request.Body;
            if (!body.CanRead || !body.CanSeek)
                return "[unavailable]";

            var originalPosition = body.Position;
            try
            {
                body.Position = 0;
                using var reader = new StreamReader(body, Encoding.UTF8, leaveOpen: true);
                return await reader.ReadToEndAsync(request.HttpContext.RequestAborted);
            }
            catch (IOException)
            {
                return "[unavailable]";
            }
            catch (OperationCanceledException) when (request.HttpContext.RequestAborted.IsCancellationRequested)
            {
                return "[unavailable]";
            }
            finally
            {
                body.Position = originalPosition;
            }
        }
    }
}
