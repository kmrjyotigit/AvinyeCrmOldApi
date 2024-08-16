using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.MIS.Support;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Mis.Queries.Support.LiveTicket;
public class GetSupportLiveTicketQuery : IRequest<PaginatedList<LiveTicketDto>>
{
    public string? SearchColumn { get; init; }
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
    : IRequestHandler<GetSupportLiveTicketQuery, PaginatedList<LiveTicketDto>>
{
    private readonly IMapper _mapper = mapper;
    private long _count = 0;
    public async Task<PaginatedList<LiveTicketDto>> Handle(GetSupportLiveTicketQuery request, CancellationToken cancellationToken)
    {
        var contact = await FetchDataFromDb(request, cancellationToken);
        return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
    }
    private async Task<List<LiveTicketDto>> FetchDataFromDb(GetSupportLiveTicketQuery request, CancellationToken cancellationToken)
    {

        var tickets = await applicationDbContext.CrmSupportTicket
            .Find(Builders<CrmSupportTicketEntity>.Filter.Eq(ticket => ticket.TicketCurrentWorkingStatus, "WORKING"))
            .ToListAsync(cancellationToken);

        var contactBook = await applicationDbContext.CrmMstContactBook
            .Find(Builders<CrmMstContactBookEntity>.Filter.Empty)
            .ToListAsync(cancellationToken);
        var mstUsers = await applicationDbContext.MstSystemUser
            .Find(Builders<MstSystemUserEntity>.Filter.Empty)
            .ToListAsync(cancellationToken);

// Perform the join operation between tickets and users
        var query = from ticket in tickets
            join mstUser in mstUsers on ticket.TicketCurrentWorkingBy equals mstUser.UserId into userS
            from user in userS.DefaultIfEmpty() // Left join
            join contactB in contactBook on ticket.ContactBookId equals contactB.ContactBookId into contactBT
            from contactG in contactBT.DefaultIfEmpty()
            select new LiveTicketDto
            {
                TicketId = ticket.TicketId,
                TicketNo = ticket.UserTicketCode,
                TicketStatus = ticket.LastActivityStatusId,
                ActivityType = ticket.LastActivityTypeId.Replace("_",""),
                ExecutiveName = user?.FirstName, // Use null-conditional operator to handle cases where user is null
                WorkStartedAt = ticket.TicketCurrentWorkingDateTimeStart,
                OrganizationName = contactG?.OrganizationName ?? string.Empty,
                ContactPerson = contactG?.ContactPersonName ?? string.Empty,
                TicketCreateDate = ticket.TicketCreateDate

            };

// Get the total count of results
        _count = query.Count();

// Implement pagination
        var contactBooks = query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

// Return the paginated list
        return contactBooks;
    }
    private async Task<PaginatedList<LiveTicketDto>> PaginateData(List<LiveTicketDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
    }
}
