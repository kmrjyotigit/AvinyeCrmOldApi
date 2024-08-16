namespace Ivt.Hangfire.JobsSettings
{
    public class JobScheduler(IServiceProvider serviceProvider)
    {
        private readonly IServiceProvider _serviceProvider = serviceProvider;

        public void ConfigureJobs()
        {

        }
    }
}
