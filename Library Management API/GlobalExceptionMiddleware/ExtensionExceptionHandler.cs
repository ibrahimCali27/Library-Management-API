namespace LibraryManagement.GlobalExceptionMiddleware
{
    public static class ExceptionMiddleware
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(
        this IApplicationBuilder app)
        {
            return app.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }
}
