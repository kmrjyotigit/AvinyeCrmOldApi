using AvinyeCrm.Support.Application.Shared.Interface;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Other;

public class ActivityStatusManage
{
    public string ActivityStatusCreateAccordingToActivityType(string activityType)
    {

        string activityStatus = string.Empty;
        if (activityType == "CLOSE_BY_ADMIN") // Close By Admin
        {
            activityStatus = "TICKET_CLOSE";
        }
        else if (activityType == "SOLVED") // Solved
        {
            activityStatus = "TICKET_SOLVED";
        }
        else // Solved
        {
            activityStatus = "WORK_START";
        }

        return activityStatus;
    }

    public string ActivityStatusCreateAccordingToActivityTypeWithProblem(string TicketId,string ActivityTypeId,ICrMDbContext applicationDbContext)
    {
        string? ticketLastStatusId = "";
        int solvedCount = 0;

        var ticketProblemStatus = applicationDbContext.CrmSupportTicketIssue.AsQueryable()
            .Where(x => x.TicketId == TicketId)
            .ToList();
        if (ticketProblemStatus.Count() > 1)
        {
            ticketLastStatusId =
                SystemStatusActivityStatusCreateAccordingToActivityTypeWithProblem(TicketId, applicationDbContext);
            // solvedCount = ticketProblemStatus.AsQueryable()
            //     .Where(x => x.LastActivityTypeId == "SOLVED").ToList().Count();
            // if (ActivityTypeId == "SOLVED")
            // {
            //     solvedCount = solvedCount + 1;
            // }
            // if (solvedCount == 0)
            // {
            //     ticketLastStatusId = "WORK_PENDING";
            //
            // }
            // else if (solvedCount == ticketProblemStatus.Count())
            // {
            //     ticketLastStatusId = "TICKET_SOLVED";
            // }
            // else
            // {
            //
            //     ticketLastStatusId = "PARTIALLY_SOLVED";
            // }
        }
        else
        {
            ticketLastStatusId = ActivityStatusCreateAccordingToActivityType(ActivityTypeId);

        }

        return ticketLastStatusId;
    }

    public string SystemStatusActivityStatusCreateAccordingToActivityTypeWithProblem(string TicketId,ICrMDbContext applicationDbContext)
    {
        string ticketLastStatusId = "";
        int solvedCount = 0;
        int noOfProblems = 0;
        int pendingProblemCount = 0;

// Get all issues related to the specific ticket and calculate the counts in a single pass
        var ticketIssues = applicationDbContext.CrmSupportTicketIssue.AsQueryable()
            .Where(x => x.TicketId == TicketId)
            .ToList();

        if (ticketIssues.Count != 0)
        {
            foreach (var issue in ticketIssues)
            {
                noOfProblems++;
                if (issue.LastActivityTypeId == "SOLVED")
                {
                    solvedCount++;
                }
                else if (issue.LastActivityTypeId != "SOLVED")
                {
                    pendingProblemCount++;
                }
            }

            if (pendingProblemCount == 0)
            {
                ticketLastStatusId = "TICKET_SOLVED";
            }
            else if (pendingProblemCount == 1)
            {
                ticketLastStatusId = "WORK_START";
            }
            else if (solvedCount < noOfProblems && solvedCount > 0)
            {
                ticketLastStatusId = "PARTIALLY_SOLVED";
            }
        }
        else
        {

        }


        // string? ticketLastStatusId = "";
        // int solvedCount = 0;
        // int noOffProblem = 0;
        // int pendingProblemCount = 0;
        //
        // var ticketProblemStatus = applicationDbContext.CrmSupportTicketIssue.AsQueryable()
        //     .Where(x => x.TicketId == TicketId)
        //     .ToList();
        // solvedCount = applicationDbContext.CrmSupportTicketIssue
        //     .AsQueryable()
        //     .Count(x => x.TicketId == TicketId && x.LastActivityTypeId == "SOLVED");
        // pendingProblemCount = applicationDbContext.CrmSupportTicketIssue
        //     .AsQueryable()
        //     .Count(x => x.TicketId == TicketId && x.LastActivityTypeId == "PENDING");
        // noOffProblem = ticketProblemStatus.Count;
        // if (pendingProblemCount == 0)
        // {
        //     ticketLastStatusId = "TICKET_SOLVED";
        // }
        // else if (solvedCount < noOffProblem && solvedCount > 0)
        // {
        //     ticketLastStatusId = "PARTIALLY_SOLVED";
        // }
        // else if (solvedCount == 0 && pendingProblemCount > 0)
        // {
        //     ticketLastStatusId = "WORK_PENDING";
        // }

        // if (ticketProblemStatus.Count() > 1)
        // {
        //     solvedCount = ticketProblemStatus.AsQueryable()
        //         .Where(x => x.LastActivityTypeId == "SOLVED").ToList().Count();
        //     if (ActivityTypeId == "SOLVED")
        //     {
        //         solvedCount = solvedCount + 1;
        //     }
        //     if (solvedCount == 0)
        //     {
        //         ticketLastStatusId = "WORK_PENDING";
        //
        //     }
        //     else if (solvedCount == ticketProblemStatus.Count())
        //     {
        //         ticketLastStatusId = "TICKET_SOLVED";
        //     }
        //     else
        //     {
        //
        //         ticketLastStatusId = "PARTIALLY_SOLVED";
        //     }
        // }
        // else
        // {
        //     ticketLastStatusId = ActivityStatusCreateAccordingToActivityType(ActivityTypeId);
        //
        // }

        return ticketLastStatusId;
    }

}
