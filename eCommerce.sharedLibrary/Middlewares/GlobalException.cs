using eCommerce.sharedLibrary.Logs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace eCommerce.sharedLibrary.Middlewares
{
    public class GlobalException
    {
        private readonly RequestDelegate _next;
        public GlobalException(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            //Declare default variables
            string message = "Sorry, Internal Server Error Occured !!, Kindly Try Again!";
            string title = "Error";
            int statusCode = (int)HttpStatusCode.InternalServerError;

            try
            {
                await _next(context);
                // check if the Response is Too Many Request // 429 Status Code
                if(context.Response.StatusCode == StatusCodes.Status429TooManyRequests)
                {
                    message = "Too Many Request made.";
                    title = "Warning";
                    statusCode = (int)StatusCodes.Status429TooManyRequests;
                    await ModifyHeader(context, message, title, statusCode);
                }

                // if the response is UnAuthorized // 401 Status code
                if(context.Response.StatusCode == StatusCodes.Status401Unauthorized)
                {
                    message = "Alert";
                    title = "You are not authorized to access";
                    statusCode = (int)StatusCodes.Status401Unauthorized;
                    await ModifyHeader(context, message, title, statusCode);
                }

                // if the Response is forbidden // 403 status code
                if(context.Response.StatusCode == StatusCodes.Status403Forbidden)
                {
                    message = "Out of Access";
                    title = "You are not allowed/required to access";
                    statusCode = (int)StatusCodes.Status403Forbidden;
                    await ModifyHeader(context, message, title, statusCode);
                }
            }
            catch (Exception ex)
            {
                //Log Original Exceptions /File, Console and Debugger
                LogException.LogExceptions(ex);

                // check if Exception is Timeout // 408 request timeout
                if(ex is TaskCanceledException || ex is TimeoutException)
                {
                    message = "Out of Time";
                    title = "Reuest timeout... try again!!";
                    statusCode = (int)StatusCodes.Status408RequestTimeout;
                }

                //Exception is caught
                // If none of the exceptions then do the default
                await ModifyHeader(context, message, title, statusCode);
            }

        }

        public async Task ModifyHeader(HttpContext context, string message, string title, int statusCode)
        {
            //display scary-free message to the client
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new ProblemDetails()
            {
                Detail = message,
                Title = title,
                Status = statusCode
            }), CancellationToken.None);
            return;
        }
    }
}
