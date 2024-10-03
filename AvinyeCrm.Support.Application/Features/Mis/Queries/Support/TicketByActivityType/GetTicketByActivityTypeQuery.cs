
using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.MIS.Support;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.TicketByActivityType;
public class TicketByActivityTypeQuery : IRequest<PaginatedList<TicketByActivityTypeDto>>
{
    public required string SearchColoum { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

internal class GetSupportLiveTicketQueryHandler(
    ICrMDbContext applicationDbContext,
    IMapper mapper,
    ICacheService cacheService)
    : IRequestHandler<TicketByActivityTypeQuery, PaginatedList<TicketByActivityTypeDto>>
{
    private readonly IMapper _mapper = mapper;

    public async Task<PaginatedList<TicketByActivityTypeDto>> Handle(TicketByActivityTypeQuery request,
        CancellationToken cancellationToken)
    {
        var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
        var filter = filterBuilder.Eq(x => x.LastActivityTypeId,request.SearchColoum.Replace(" ","_"));
    var ticketProjection = Builders<CrmSupportTicketEntity>.Projection.Expression(ticket => new
    {
        ticket.TicketId,
        ticket.UserTicketCode,
        ticket.LastActivityTypeId,
        ticket.LastActivityById,
        ticket.ContactNo,
        ticket.ContactBookId,
        ticket.TicketCreateDate,
        ticket.LastActivityStatusId,
        ticket.LastActivityDateTime,
        ticket.TicketCurrentWorkingStatus
    });

    var contactBookProjection = Builders<CrmMstContactBookEntity>.Projection.Expression(c => new
    {
        c.ContactBookId,
        c.OrganizationName,
        c.ContactPersonName
    });

    var systemUserProjection = Builders<MstSystemUserEntity>.Projection.Expression(u => new
    {
        u.UserId,
        u.FirstName
    });

    var myTickets = await applicationDbContext.CrmSupportTicket
        .Find(filter)
        .Project(ticketProjection)
        .ToListAsync(cancellationToken);

    var contactBookIds = myTickets.Select(t => t.ContactBookId).Distinct().ToList();
    var systemUserIds = myTickets.Select(t => t.LastActivityById).Distinct().ToList();

    var contactBookTask = applicationDbContext.CrmMstContactBook
        .Find(c => contactBookIds.Contains(c.ContactBookId))
        .Project(contactBookProjection)
        .ToListAsync(cancellationToken);

    var systemUserTask = applicationDbContext.MstSystemUser
        .Find(u => systemUserIds.Contains(u.UserId))
        .Project(systemUserProjection)
        .ToListAsync(cancellationToken);

    await Task.WhenAll(contactBookTask, systemUserTask);

    var contactBook = contactBookTask.Result;
    var mySystemUser = systemUserTask.Result;

    var query = from myTicket in myTickets
                join contactB in contactBook on myTicket.ContactBookId equals contactB.ContactBookId into contactBooks
                from contactG in contactBooks.DefaultIfEmpty()
                join mySystemU in mySystemUser on myTicket.LastActivityById equals mySystemU.UserId into mySystemUs
                from mySys in mySystemUs.DefaultIfEmpty()
                select new TicketByActivityTypeDto
                {
                    TicketId = myTicket.TicketId,
                    UserTicketCode = myTicket.UserTicketCode,
                    TicketLastActivityType = myTicket.LastActivityTypeId?.ToString().Replace("_", " "),
                    TicketLastActivityBy = mySys?.FirstName,
                    ContactNo = myTicket.ContactNo,
                    OrganizationName = contactG?.OrganizationName ?? string.Empty,
                    ContactPersonName = contactG?.ContactPersonName ?? string.Empty,
                    TicketCreateDate = myTicket.TicketCreateDate,
                    TicketLastActivityStatus = myTicket.LastActivityStatusId?.ToString().Replace("_", " "),
                    TicketLastActivityDate = myTicket.LastActivityDateTime
                };
    var pagedResult = query
        .Skip((request.PageNumber - 1) * request.PageSize)
        .Take(request.PageSize)
        .ToList().OrderByDescending(x => x.TicketLastActivityDate) ;

    return await pagedResult.AsQueryable()
        .PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
    }
}

