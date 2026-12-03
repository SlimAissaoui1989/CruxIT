using CruxIT.Library.API.Controller;
using CruxIT.Library.API.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UAParser;

namespace CruxIT.Library.API.Middlewares
{
    public class RequestLogging
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLogging> _logger;

        public RequestLogging(RequestDelegate next, ILogger<RequestLogging> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Call the next middleware in the pipeline
            await _next(context);

            LogRequest(context);
        }

        private void LogRequest(HttpContext context)
        {
            _logger.LogInformation("{RequestInfo}", FormatRequestInfo(context, context.Response.StatusCode));
        }

        internal static string FormatRequestInfo(HttpContext context, int statusCode)
        {
            var method = context.Request.Method;
            var path = context.Request.Path;
            var browser = context.Items[CxLibraryApiConstValues.BrowserItemTag];

            var os = context.Items[CxLibraryApiConstValues.OsTag];

            var device = context.Items[CxLibraryApiConstValues.DeviceTag];

            var ipAddress = context.Items[CxLibraryApiConstValues.IpAdressTag];

            var currentUserId = context.Items[CxLibraryApiConstValues.UserIdTag];

            var currentUserName = context.Items[CxLibraryApiConstValues.UserNameTag];

            var currentRoleId = context.Items[CxLibraryApiConstValues.RoleIdTag];

            var currentRoleName = context.Items[CxLibraryApiConstValues.RoleNameTag];

            var currentLanguage = context.Items[CxLibraryApiConstValues.LanguageTag];

            string responseStatus = ((HttpStatusCode)statusCode).ToString();

            // Log the information
            return $"Request Info: Method: {method}" +
                $", Path: {path}" +
                $", Browser: {browser}" +
                $", OS: {os}" +
                $", Device: {device}" +
                $", IP: {ipAddress?.ToString()}" +
                $", UserId: {currentUserId}" +
                $", UserName: {currentUserName}" +
                $", RoleId: {currentRoleId}" +
                $", RoleName: {currentRoleName}" +
                $", Language: {currentLanguage}" +
                $", Status: {responseStatus}";
        }
    }
}
