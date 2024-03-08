using Hangfire;
using ReconDevTrack.Services;

namespace ReconDevTrack.TimeKeeper
{
    public class HangfireConfiguration
    {
        public static void ConfigureHangfireJobs(IApplicationBuilder app, IRecurringJobManager recurringJobManager, EmailSender emailService)
        {
            app.UseHangfireServer();
            app.UseHangfireDashboard();
            recurringJobManager.AddOrUpdate("send-project-notifications", () => emailService.SendEmailAsync("","",""), Cron.Daily);
        }
    }

}
