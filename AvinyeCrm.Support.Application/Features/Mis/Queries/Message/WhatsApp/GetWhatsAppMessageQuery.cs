using System.Text.Json;
using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.MIS.Message;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using AvinyeCrm.Support.Domain.Entity.WhatsAppMessage;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Message.WhatsApp;

public class GetWhatsAppMessageLogQuery : IRequest<PaginatedList<WhatsAppMessageDto>>
{
    public string? SearchColoum { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

internal class GetWhatsAppMessageLogQueryHandler(
    ICrMDbContext applicationDbContext,
    IMapper mapper,
    ICacheService cacheService)
    : IRequestHandler<GetWhatsAppMessageLogQuery, PaginatedList<WhatsAppMessageDto>>
{
    private readonly IMapper _mapper = mapper;
    private long _count = 0;

    

    public async Task<PaginatedList<WhatsAppMessageDto>> Handle(GetWhatsAppMessageLogQuery request, CancellationToken cancellationToken)
    {
        try
        {
             var filterBuilder = Builders<WhatsAppMessageLog>.Filter;
            var filters = filterBuilder.Empty;

            if (!string.IsNullOrEmpty(request.SearchColoum))
            {
                var searchParamsName = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                if (searchParamsName != null)
                {
                    var solvedStatuses = request.SearchValue?.Split(',').Select(s => s.Trim()).ToArray();
                    foreach (var searchFilter in from param in searchParamsName
                                                 where !string.IsNullOrEmpty(param.matchColoum) && !string.IsNullOrEmpty(param.matchValue)
                                                 let searchColumn = param.matchColoum.ToLower()
                                                // let searchValue = Regex.Replace(param.matchValue.Trim(), @"[\W_]+", " ") // Trim and remove special characters
                                                let searchValue = param.matchValue.Trim()
                                                 select searchColumn switch
                                                 {
                                                     "global" => filterBuilder.Or(
                                                         filterBuilder.Regex("MessageFrom", new BsonRegularExpression(searchValue, "i")),
                                                         filterBuilder.Regex("MessageText", new BsonRegularExpression(searchValue, "i"))
                                                     ),
                                                     "messageFrom" => filterBuilder.Regex("MessageFrom", new BsonRegularExpression(searchValue, "i")),
                                                     _ => filters
                                                 })
                    {
                        filters = filterBuilder.And(filters, searchFilter);
                    }

                    // if (solvedStatuses != null)
                    // {
                    //     filters = filterBuilder.And(filters, filterBuilder.Nin("LastActivityStatusId", solvedStatuses));
                    // }
                }
            }
       
            var supportTicketsTask = applicationDbContext.CrmSupportTicket
                .Find(Builders<CrmSupportTicketEntity>.Filter.Empty)
                .Project(x => new
                {
                    x.TicketId,
                    x.UserTicketCode,
                    x.ContactNo,
                    x.ContactPersonId,
                    x.OrganizationId,
                    x.LastActivityTypeId,
                    x.LastActivityStatusId,
                    x.TicketCreateDate,
                })
                .ToListAsync(cancellationToken);

            var contactsTask = applicationDbContext.CrmMstContact
                .Find(Builders<CrmMstContactEntity>.Filter.Empty)
                .Project(x => new
                {
                    x.ContactId,
                    x.FirstName
                })
                .ToListAsync(cancellationToken);

            var organizationsTask = applicationDbContext.CrmMstOrganization
                .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
                .Project(x => new
                {
                    x.OrganizationId,
                    x.OrganizationName
                })
                .ToListAsync(cancellationToken);

            var messageTask = applicationDbContext.WhatsAppMessageLog
                .Find(filters)
                .Project(x => new
                {
                    x.Id,
                    x.TicketId,
                    x.MessageText,
                    x.MessageFrom
                })
                .ToListAsync(cancellationToken);

            await Task.WhenAll(supportTicketsTask, contactsTask, organizationsTask, messageTask);

            var supportTickets = await supportTicketsTask;
            var contacts = await contactsTask;
            var organizations = await organizationsTask;
            var messages = await messageTask;

            var query = from msg in messages
                join ticket in supportTickets on msg.TicketId equals ticket.TicketId into ticketGroup
                from ticket in ticketGroup.DefaultIfEmpty()
                join contact in contacts on ticket?.ContactPersonId equals contact.ContactId into contactGroup
                from contact in contactGroup.DefaultIfEmpty()
                join organization in organizations on ticket?.OrganizationId equals organization.OrganizationId into orgGroup
                from organization in orgGroup.DefaultIfEmpty()
                // join organization in organizations on ticket.OrganizationId equals organization.OrganizationId into orgGroup
                // from organization in orgGroup.DefaultIfEmpty()
                select new WhatsAppMessageDto
                {
                    TicketId = ticket?.TicketId ?? string.Empty,
                    MessageDetail =msg?.MessageText ?? string.Empty,
                    TicketNo = ticket?.UserTicketCode ?? string.Empty,
                    TicketStatus = ticket?.LastActivityStatusId?.Replace("_", "") ?? string.Empty,
                    ActivityType = ticket?.LastActivityTypeId?.Replace("_", "") ?? string.Empty,
                    OrganizationName = organization?.OrganizationName ?? string.Empty,
                    ContactPerson = contact?.FirstName ?? "Unknown Contact", // Handle null case
                    TicketCreateDate = ticket?.TicketCreateDate ?? DateTime.MinValue, // Ensure null safety for DateTime
                    MobileNumber=msg?.MessageFrom ?? string.Empty,
                    
                };
            var sortedQuery = query.OrderByDescending(x => x.TicketCreateDate); 
            _count = query.Count(); // If needed, convert to asynchronous: `await query.CountAsync();`
            var pagedResult = sortedQuery
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return await pagedResult.AsQueryable()
                .PaginatedListAsync(request.PageNumber, request.PageSize, _count, cancellationToken);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

   
}