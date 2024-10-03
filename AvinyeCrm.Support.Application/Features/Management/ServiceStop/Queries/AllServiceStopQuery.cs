using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Dto.SystemManagement;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.ServiceStop.Queries;
public class AllServiceStopQuery : IRequest<PaginatedList<ServiceStopDto>>
{
    public string? SearchColumn { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

internal class AllOrganizationQueryHandler(
    ICrMDbContext applicationDbContext,
    IMapper mapper,
    ICacheService cacheService)
    : IRequestHandler<AllServiceStopQuery, PaginatedList<ServiceStopDto>>
{
    private readonly IMapper _mapper = mapper;
    private long _count = 0;
    public async Task<PaginatedList<ServiceStopDto>> Handle(AllServiceStopQuery request, CancellationToken cancellationToken)
    {
        var contact = await FetchDataFromDb(request, cancellationToken);
        return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
    }
    private async Task<List<ServiceStopDto>> FetchDataFromDb(AllServiceStopQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var serviceStops = await applicationDbContext.ServiceStop
                .Find(Builders<ServiceStopEntity>.Filter.Empty)
                .ToListAsync(cancellationToken);
            var organizations = await applicationDbContext.CrmMstOrganization
                .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
                .ToListAsync(cancellationToken);
            var users = await applicationDbContext.MstSystemUser
                .Find(Builders<MstSystemUserEntity>.Filter.Empty)
                .ToListAsync(cancellationToken);
            var query = from serviceStop in serviceStops
                join organization in organizations on serviceStop.OrganizationId equals organization.OrganizationId into orgDetail
                from org in orgDetail.DefaultIfEmpty()
                join user in users on serviceStop.ServiceStopBy equals user.UserId into userDetail
                from userInfo in userDetail.DefaultIfEmpty()
                select new ServiceStopDto
                {
                    ServiceStopLogId =!string.IsNullOrEmpty(serviceStop?.ServiceStopLogId) ? serviceStop.ServiceStopLogId : null,
                    ServiceStopBy=!string.IsNullOrEmpty(userInfo?.FirstName) ? userInfo.FirstName : null,
                     ServiceStopDate=serviceStop.ServiceStopDate,
                    ServiceStopReason =!string.IsNullOrEmpty(serviceStop?.ServiceStopReason) ? serviceStop.ServiceStopReason.Replace("_"," ") : null,
                    ServiceStopRemarks=!string.IsNullOrEmpty(serviceStop.ServiceStopRemarks) ? serviceStop.ServiceStopRemarks : null,
                     IsActive =serviceStop.IsActive == 1 ? "Active" : "Deactive",
                     OrganizationName=org != null && org.OrganizationName != "" ? org.OrganizationName : null,   
                };
            _count = query.Count();
            var contactBooks = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();
            return contactBooks;
        }
        catch (Exception ex)
        {
            return new List<ServiceStopDto>();
        }
    }
    private async Task<PaginatedList<ServiceStopDto>> PaginateData(List<ServiceStopDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
    }
}
