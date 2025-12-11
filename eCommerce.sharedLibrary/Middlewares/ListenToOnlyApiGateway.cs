using eCommerce.sharedLibrary.Logs;
using Microsoft.AspNetCore.Http;

namespace eCommerce.sharedLibrary.Middlewares
{
    public class ListenToOnlyApiGateway
    {
        private readonly RequestDelegate _next;
        public ListenToOnlyApiGateway(RequestDelegate next)
        {
            _next = next;  
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                //Extract specific header from the Request
                var signedHeader = context.Request.Headers["Api-Gateway"];
                //Null means, the request is not coming from the Api-Gateway // 503 service Unavailable
                if(signedHeader.FirstOrDefault() == null)
                {
                    context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                    await context.Response.WriteAsync("Sorry, Service is UnAvailable");
                    return;
                }
                else
                {
                    await _next(context);
                }
            }
            catch (Exception ex)
            {
                //Log Original Exceptions /File, Console and Debugger
                LogException.LogExceptions(ex);
            }
        }
    }
}
