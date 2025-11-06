using Microsoft.AspNetCore.Mvc.Filters;

namespace apiloginWES_TEST.Filters
{
    public class JapanTimezoneFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            try
            {
                // Get Japan Standard Time (UTC+9)
                var japanTime = DateTime.UtcNow.AddHours(9);
                var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");

                // Format date in HTTP standard format with JST
                var formattedDate = japanTime.ToString("ddd, dd MMM yyyy HH:mm:ss") + " JST";

                // Set the date header with Japan time (this will override the default)
                context.HttpContext.Response.Headers["date"] = formattedDate;

                // Also add custom header for reference
                context.HttpContext.Response.Headers["X-Japan-Time"] = formattedDate;

                // Add a custom header for the original request time in UTC
                var originalRequestTime = DateTime.UtcNow.ToString("ddd, dd MMM yyyy HH:mm:ss") + " UTC";
                context.HttpContext.Response.Headers["X-Original-Request-Time"] = originalRequestTime;
            }
            catch (Exception ex)
            {
                // Log error but don't break the response
                Console.WriteLine($"Error setting Japan timezone: {ex.Message}");
            }

            base.OnActionExecuted(context);
        }
    }
}
