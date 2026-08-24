namespace RequestLogginDemo.Middleware
{
    public static class RequestLogginMiddlwareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestLogginMiddleware>();
        }
    }
}
