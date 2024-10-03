using Hangfire;
using Ivt.Hangfire.Interface;
using Microsoft.AspNetCore.Mvc;


namespace Ivt.Hangfire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HangfireController(IBackgroundJobClient backgroundJobClient, IRecurringJobManager recurringJobManager,ICrMDbContext applicationDbContext)
        : ControllerBase
    {
        private readonly ICrMDbContext _applicationDbContext = applicationDbContext;
        private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient;

        // [HttpGet]
        // [Route("RecurringJobsXtremeIVR")]
        // // [Obsolete("Obsolete")]
        // public void RecurringJobsXtremeIvr(ICreateTicketService createTicket,CancellationToken cancellationToken)
        // {
        //
        //     recurringJobManager.AddOrUpdate("103", () => createTicket.PostCreateIvrTicket(), Cron.MinuteInterval(5));
        //     // return "Welcome Kumar";
        // }

        [HttpGet]
        [Route("IVR")]
        // [Obsolete("Obsolete")]
        public void RecurringJobsXtremeIvrs(ICreateTicketService createTicket,CancellationToken cancellationToken)
        {
            // CreateSupportTicketIvrCall obg = new CreateSupportTicketIvrCall();
            // XtremeSoftIVR obg = new XtremeSoftIVR();
             createTicket.PostCreateIvrTicket();
            // return "Welcome Kumar";
        }

        // [HttpGet]
        // [Route("RecurringJobsXtremeCallQueue")]
        // public string RecurringJobsXtremeCallQueue()
        // {
        //     // XtremeSoftCallQueueUpdate obg = new XtremeSoftCallQueueUpdate();
        //     // recurringJobManager.AddOrUpdate("105", () => obg.CallQueueUpdate(), Cron.MinuteInterval(10));
        //     // return "Welcome Kumar";
        // }
        //
        // [HttpGet]
        // [Route("RecurringJobsSaIVR")]
        // public string RecurringJobsSaIVR()
        // {
        //     // SaIIVR obg = new SaIIVR();
        //     // recurringJobManager.AddOrUpdate("104", () => obg.SaIvrSyanc(), Cron.MinuteInterval(5));
        //     // return "Welcome Kumar";
        // }
        //[HttpGet]
        //[Route("RecurringJobsSaIVR")]
        //public string RecurringJobsSaIVR()
        //{
        //    SaReminderService obg = new SaReminderService();
        //    _recurringJobManager.AddOrUpdate("105", () => obg.POSTCrmReminder(""), Cron.MinuteInterval(5));
        //    return "Welcome Kumar";
        //}

    }
}
