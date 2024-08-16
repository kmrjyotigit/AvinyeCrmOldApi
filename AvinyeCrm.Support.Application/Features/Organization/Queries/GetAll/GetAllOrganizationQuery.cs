// using AutoMapper;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Organization.Queries.GetAll
// {
//     public class AllOrganizationQuery : IRequest<PaginatedList<CrmMstOrganizationDto>>
//     {
//         public string? SearchColoum { get; init; }
//         public string? SearchValue { get; init; }
//         public string? SortColumn { get; init; }
//         public string? SortOrder { get; init; }
//         public string? Fields { get; init; }
//         public int PageNumber { get; init; } = 1;
//         public int PageSize { get; init; } = 10;
//         internal class AllQuickOrganizationQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//             : IRequestHandler<AllOrganizationQuery, PaginatedList<CrmMstOrganizationDto>>
//         {
//             private readonly IMapper _mapper = mapper;
//
//             public async Task<PaginatedList<CrmMstOrganizationDto>> Handle(AllOrganizationQuery request, CancellationToken cancellationToken)
//             {
//                 var crmMstOrganization= new List<CrmMstOrganizationDto>();
//                 var organizationCollections =  applicationDbContext.CrmMstOrganization.AsQueryable().Select(x=> new {x.OrganizationId,x.MasterOrganizationId,x.OwnerName,x.OrganizationName,x.BusinessTypeId,x.BusinessTradeId,x.OrganizationTypeId,x.PrimaryMobileNo,x.PrimaryEmailId,x.Location,x.PinCode,x.IsActive,x.IsDeleted}).Where(_=>true);
//
//                 if (request.SearchValue != null)
//                 {
//                     var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
//                     if (searchParam != null)
//                         foreach (var param in searchParam)
//                         {
//                             if (request.SearchColoum?.ToLower() == "all")
//                             {
//                                 organizationCollections = organizationCollections.Where(x => x.OwnerName!.Contains(request.SearchValue) || x.PrimaryEmailId!.Contains(request.SearchValue) || x.PrimaryMobileNo!.Contains(request.SearchValue) || x.BusinessTradeId!.Contains(request.SearchValue) || x.BusinessTypeId!.Contains(request.SearchValue));
//                             }
//                             else if (request.SearchColoum?.ToLower() == "BusinessTrade".ToLower())
//                             {
//                                 organizationCollections = organizationCollections.Where(x =>
//                                     x.BusinessTradeId!.Contains(request.SearchValue));
//                             }
//                             else if (request.SearchColoum?.ToLower() == "BusinessType".ToLower())
//                             {
//                                 organizationCollections = organizationCollections.Where(x =>
//                                     x.BusinessTypeId!.Contains(request.SearchValue));
//
//                             }
//                             else if (request.SearchColoum?.ToLower() == "OrganizationName".ToLower())
//                             {
//                                 organizationCollections = organizationCollections.Where(x =>
//                                     x.OrganizationName!.Contains(request.SearchValue));
//
//                             }
//                             else if (request.SearchColoum?.ToLower() == "organizationOwnerName".ToLower())
//                             {
//                                 organizationCollections = organizationCollections.Where(x =>
//                                     x.OwnerName!.Contains(request.SearchValue));
//
//                             }
//                             else if (request.SearchColoum?.ToLower() == "organizationPrimaryEmailId".ToLower())
//                             {
//                                 organizationCollections = organizationCollections.Where(x =>
//                                     x.PrimaryEmailId!.Contains(request.SearchValue));
//                             }
//                         }
//                 }
//                 var result = await organizationCollections.Select(x => new CrmMstOrganizationDto
//                 {
//                     OrganizationId = x.OrganizationId,
//                     OrganizationName = x.OrganizationName,
//                     BusinessTrade = x.BusinessTradeId ?? "No business trade found",
//                     BusinessType = x.BusinessTypeId ?? "No business type  found",
//                     Location = x.Location,
//                     PinCode = x.PinCode,
//                     OwnerName = x.OwnerName,
//                     PrimaryEmailId = x.PrimaryEmailId,
//                     PrimaryMobileNo = x.PrimaryMobileNo,
//                     IsActive = x.IsActive == 1 ? "Active" : "Deactive",
//                     OrganizationType = x.OrganizationTypeId
//                 }).PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
//                 return result;
//
//             }
//         }
//     }
// }


using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Organization.Queries.GetAll;
public class AllOrganizationQuery : IRequest<PaginatedList<CrmMstOrganizationDto>>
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
    : IRequestHandler<AllOrganizationQuery, PaginatedList<CrmMstOrganizationDto>>
{
    private readonly IMapper _mapper = mapper;
    private long _count = 0;
    public async Task<PaginatedList<CrmMstOrganizationDto>> Handle(AllOrganizationQuery request, CancellationToken cancellationToken)
    {
        var contact = await FetchDataFromDb(request, cancellationToken);
        return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
    }
    private async Task<List<CrmMstOrganizationDto>> FetchDataFromDb(AllOrganizationQuery request, CancellationToken cancellationToken)
    {

        var organizations = await applicationDbContext.CrmMstOrganization
            .Find(Builders<CrmMstOrganizationEntity>.Filter.Empty)
            .ToListAsync(cancellationToken);
        var businessTypes = await applicationDbContext.CrmMstBusinessType
            .Find(Builders<CrmMstBusinessTypeEntity>.Filter.Empty)
            .ToListAsync(cancellationToken);
        var businessTrades = await applicationDbContext.CrmMstBusinessTrade
            .Find(Builders<CrmMstBusinessTradeEntity>.Filter.Empty)
            .ToListAsync(cancellationToken);
        var organizationTypes = await applicationDbContext.CrmMstOrganizationType
            .Find(Builders<CrmMstOrganizationTypeEntity>.Filter.Empty)
            .ToListAsync(cancellationToken);
        var query = from organization in organizations
             join businessType in businessTypes on organization.BusinessTypeId equals businessType.BusinessTypeId into busTypeGroup
             from busType in busTypeGroup.DefaultIfEmpty()
             join businessTrade in businessTrades on organization.BusinessTradeId equals businessTrade.BusinessTradeId into businessTradeGroup
             from busTrade in businessTradeGroup.DefaultIfEmpty()
             join organizationType in organizationTypes on organization.OrganizationTypeId equals organizationType.OrganizationTypeId into organizationTypeGroup
             from orgType in organizationTypeGroup.DefaultIfEmpty()
            select new CrmMstOrganizationDto
            {
                OrganizationId = organization.OrganizationId,
                PrimaryMobileNo = organization.PrimaryMobileNo,
                OwnerName = organization.OwnerName,
                PrimaryEmailId = organization.PrimaryEmailId,
                OrganizationName = organization.OrganizationName,
                BusinessTrade = busTrade != null ? busTrade.BusinessTrade : "No organization found",
                BusinessType =  busType != null ? busType.BusinessType : "No organization found",
                OrganizationType =  orgType != null ? orgType.OrganizationType : "No organization found",
                Location = organization.Location,
                PinCode = organization.PinCode,
                IsActive =organization.IsActive == 1 ? "Active" : "Deactive"
            };
        _count = query.Count();
        var contactBooks = query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();
        return contactBooks;
    }
    private async Task<PaginatedList<CrmMstOrganizationDto>> PaginateData(List<CrmMstOrganizationDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
    }
}
