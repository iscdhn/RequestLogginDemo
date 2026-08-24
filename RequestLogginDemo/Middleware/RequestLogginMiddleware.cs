using System.Diagnostics;
using System.IO;
using System.Threading;
namespace RequestLogginDemo.Middleware
{
    public class RequestLogginMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly SemaphoreSlim _fileLock = new(1, 1);

        public RequestLogginMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            await LogAsync(
                "------Request Logging Middleware Start------",
                $"Request Method: {context.Request.Method}",
                $"Request Path: {context.Request.Path}",
                $"Host: {context.Request.Host}"
            );

            await _next(context);

            stopwatch.Stop();

            await LogAsync(
                $"Request Processing Time: {stopwatch.ElapsedMilliseconds} ms",
                "------Request Logging Middleware Stop------"
            );
        }

        private static string GetLogPath()
        {
            return "RequestLog.txt";
        }

        private static async Task LogAsync(params string[] lines)
        {
            await _fileLock.WaitAsync();
            try
            {
                var path = GetLogPath();
                // Open with FileShare.Read so other processes can read the file while we append.
                using var fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read);
                using var sw = new StreamWriter(fs);
                foreach (var line in lines)
                {
                    await sw.WriteLineAsync(line);
                }
                await sw.FlushAsync();
            }
            finally
            {
                _fileLock.Release();
            }
        }
    }
}
