namespace APIGateway_Using_Ocelot.Middlewares
{
    public class MyCustomeMiddleware
    {
        private readonly RequestDelegate _next;
        public MyCustomeMiddleware(RequestDelegate requestDelegate)
        {
            _next = requestDelegate;   
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("Before going to next middleware");
            await _next(context);
            Console.WriteLine("After getting the response");
        }
    }

    public static class Extensions
    {
        public static IApplicationBuilder UseMyCustomeMiddleware(this IApplicationBuilder app)
        {
           return app.UseMiddleware<MyCustomeMiddleware>();
        }
    }
}
