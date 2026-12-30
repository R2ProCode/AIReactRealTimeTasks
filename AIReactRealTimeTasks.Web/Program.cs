using AIReactRealTimeTasks.Web.Hubs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Serilog;

namespace AIReactRealTimeTasks.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseSerilog((context, config) => config
                .ReadFrom.Configuration(context.Configuration)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14));
            builder.Services.AddControllersWithViews();
            builder.Services.AddSignalR();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
            }

            //app.UseHttpsRedirection();
            app.UseMiddleware<ExceptionLoggingMiddleware>();
            app.UseStaticFiles();
            app.UseSerilogRequestLogging();
            if (app.Environment.IsDevelopment())
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "npm",
                    Arguments = "run dev",
                    WorkingDirectory = Path.Combine(Directory.GetCurrentDirectory(), "ClientApp"),
                    UseShellExecute = true
                };
        
                var spaProcess = System.Diagnostics.Process.Start(psi);
                app.Lifetime.ApplicationStopping.Register(() =>
                {
                    if (spaProcess is { HasExited: false })
                    {
                        spaProcess.Kill(true);
                    }
                });
            }
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapHub<TasksHub>("/hubs/tasks");


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller}/{action=Index}/{id?}");

            app.MapFallbackToFile("index.html");

            app.Run();
        }
    }
}
