// using AutoMapper;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using MediatR;
// using Microsoft.Extensions.Caching.Memory;
// using MongoDB.Driver;
// using MongoDB.Driver.Linq;
//
// namespace AvinyeCrm.Support.Application.Features.ContactBook.Queries.GetAll;
// //
// public class AllContactBookQuery : IRequest<PaginatedList<CrmMstContactBookDto>>
// {
//     public string? SearchColumn { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;

//     internal class AllContactBookQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper, IMemoryCache cache)
//         : IRequestHandler<AllContactBookQuery, PaginatedList<CrmMstContactBookDto>>
//     {
//         public async Task<PaginatedList<CrmMstContactBookDto>> Handle(AllContactBookQuery request, CancellationToken cancellationToken)
//         {
//             // Define the filter to include only documents that are not deleted
//             var filter = Builders<CrmMstContactBookEntity>.Filter.Ne(x => x.ContactBookId,null);
//
//             // Define the projection to include only the necessary fields
//             var projection = Builders<CrmMstContactBookEntity>.Projection
//                 .Include(x => x.ContactBookId)
//                 .Include(x => x.CommunicationDetail)
//                 .Include(x => x.ContactPersonName)
//                 .Include(x => x.OrganizationName)
//                 .Include(x => x.OrganizationId)
//                 .Include(x => x.ContactPersonId)
//                 .Include(x => x.LedgerId)
//                 .Include(x => x.LedgerName)
//                 .Include(x => x.TicketNo)
//                 .Include(x => x.TicketId);
//             var projectionCount = Builders<CrmMstContactBookEntity>.Projection
//                 .Include(x => x.ContactBookId);
//
//             if (!cache.TryGetValue("contactBook", out List<CrmMstContactBookDto>? contactBooks))
//             {
//                 var cacheEntryOptions = new MemoryCacheEntryOptions
//                 {
//                     AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30),
//                     SlidingExpiration = TimeSpan.FromSeconds(30),
//                     Size = 1024
//                 };
//                 long contactCount =  applicationDbContext.CrmMstContactBook
//                     .Find(filter)
//                     .Project<CrmMstContactBookEntity>(projection)
//                     .Skip((request.PageNumber - 1) * request.PageSize)
//                     .Limit(request.PageSize)
//                     .Count();
//                 // Fetch the documents from MongoDB with the applied filter and projection, and paginate the results
//                 var contactBookEntities = await applicationDbContext.CrmMstContactBook
//                     .Find(filter)
//                     .Project<CrmMstContactBookEntity>(projection)
//                     .Skip((request.PageNumber - 1) * request.PageSize)
//                     .Limit(request.PageSize)
//                     .ToListAsync(cancellationToken);
//
//                 // Convert the fetched documents to a list of CrmMstContactBookDto
//                 contactBooks = (List<CrmMstContactBookDto>?)contactBookEntities.Select(x => new CrmMstContactBookDto
//                 {
//                     ContactBookId = x.ContactBookId,
//                     CommunicationDetail = x.CommunicationDetail,
//                     ContactPersonId = x.ContactPersonId,
//                     ContactPersonName = x.ContactPersonName,
//                     CompanyRowId = x.CompanyRowId,
//                     OrganizationName = x.OrganizationName,
//                     OrganizationId = x.OrganizationId,
//                     LedgerId = x.LedgerId,
//                     TicketId = x.TicketId,
//                     TicketNo = x.TicketNo,
//
//                 }).ToList();
//                // contactBooks = mapper.Map<List<CrmMstContactBookDto>>(contactBookEntities);
//
//                 cache.Set("contactBook", contactBooks, cacheEntryOptions);
//             }
//
//             if (contactBooks != null)
//             {
//                 var result = await contactBooks.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
//                 return result;
//             }
//             else
//             {
//                 return null;
//             }
//         }
//     }
// }



//     internal class AllContactBookQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper, ICacheService cacheService)
//         : IRequestHandler<AllContactBookQuery, PaginatedList<CrmMstContactBookDto>>
//     {
//         long _count = 0;
//         public async Task<PaginatedList<CrmMstContactBookDto>> Handle(AllContactBookQuery request,
//             CancellationToken cancellationToken)
//         {
//             var projection = CreateProjection();
//             var contactBooks = cacheService.Get<List<CrmMstContactBookDto>>("contactBook") ?? await FetchDataFromDb(request, projection, cancellationToken);
//             return await PaginateData(contactBooks, request.PageNumber, request.PageSize, cancellationToken);
//         }
//         private ProjectionDefinition<CrmMstContactBookEntity> CreateProjection()
//         {
//             return Builders<CrmMstContactBookEntity>.Projection
//                 .Include(x => x.ContactBookId)
//                 .Include(x => x.CommunicationDetail)
//                 .Include(x => x.ContactPersonName)
//                 .Include(x => x.OrganizationName)
//                 .Include(x => x.OrganizationId)
//                 .Include(x => x.ContactPersonId)
//                 .Include(x => x.LedgerId)
//                 .Include(x => x.LedgerName)
//                 .Include(x => x.TicketNo)
//                 .Include(x => x.TicketId);
//         }
//         private async Task<List<CrmMstContactBookDto>> FetchDataFromDb(AllContactBookQuery request,
//             ProjectionDefinition<CrmMstContactBookEntity> projection, CancellationToken cancellationToken)
//         {
//             var filter = Builders<CrmMstContactBookEntity>.Filter.Ne(x => x.ContactBookId, null);
//             var contactBookEntities = await applicationDbContext.CrmMstContactBook
//                 .Find(filter)
//                 .Project<CrmMstContactBookEntity>(projection)
//                 .Skip((request.PageNumber - 1) * request.PageSize)
//                 .Limit(request.PageSize)
//                 .ToListAsync(cancellationToken);
//             var filters = Builders<CrmMstContactBookEntity>.Filter.Empty;
//              _count = await applicationDbContext.CrmMstContactBook.CountDocumentsAsync(filters, cancellationToken: cancellationToken);
//
//             var contactBooks = ConvertEntitiesToDto(contactBookEntities);
//             cacheService.Set("contactBook", contactBooks, TimeSpan.FromSeconds(1));
//
//             return contactBooks;
//         }
//
//         private List<CrmMstContactBookDto> ConvertEntitiesToDto(List<CrmMstContactBookEntity> contactBookEntities)
//         {
//             return contactBookEntities.Select(x => new CrmMstContactBookDto
//             {
//                 ContactBookId = x.ContactBookId,
//                 ContactNo = x.CommunicationDetail,
//                 ContactPersonName = x.ContactPersonName,
//                 ContactPersonId = x.ContactPersonId,
//                 ContactRowId = x.ContactRowId,
//                 CompanyRowId = x.CompanyRowId,
//                 TicketNo = x.TicketNo,
//                 TicketId = x.TicketId,
//                 OrganizationName = x.OrganizationName,
//                 OrganizationId = x.OrganizationId,
//                 TicketLastActivity = x.LastActivityTypeId,
//                 TicketLastStatus = x.LastActivityStatusId
//                 // Conversion logic here...
//             }).ToList();
//         }
//         private async Task<PaginatedList<CrmMstContactBookDto>> PaginateData(List<CrmMstContactBookDto> contactBooks,
//             int pageNumber, int pageSize, CancellationToken cancellationToken)
//         {
//             return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
//         }
//     }
// }

// using AutoMapper;
// using AvinyeCrm.Support.Application.Shared.Extensions;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Shared.Models;
// using AvinyeCrm.Support.Domain.Dto;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.ContactBook.Queries.GetAll;
//
// public class AllContactBookQuery : IRequest<PaginatedList<CrmMstContactBookDto>>
// {
//     public string? SearchColumn { get; init; }
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
// }
//
// internal class AllContactBookQueryHandler(
//     ICrMDbContext applicationDbContext,
//     IMapper mapper,
//     ICacheService cacheService)
//     : IRequestHandler<AllContactBookQuery, PaginatedList<CrmMstContactBookDto>>
// {
//     private readonly IMapper _mapper = mapper;
//     private long _count = 0;
//
//     public async Task<PaginatedList<CrmMstContactBookDto>> Handle(AllContactBookQuery request, CancellationToken cancellationToken)
//     {
//         var contactBooks = cacheService.Get<List<CrmMstContactBookDto>>("contactBook") ?? await FetchDataFromDb(request, cancellationToken);
//         return await PaginateData(contactBooks, request.PageNumber, request.PageSize, cancellationToken);
//     }
//
//     private ProjectionDefinition<CrmMstContactBookEntity> CreateProjection() => Builders<CrmMstContactBookEntity>.Projection
//         .Include(x => x.ContactBookId)
//         .Include(x => x.CommunicationDetail)
//         .Include(x => x.ContactPersonName)
//         .Include(x => x.OrganizationName)
//         .Include(x => x.OrganizationId)
//         .Include(x => x.ContactPersonId)
//         .Include(x => x.LedgerId)
//         .Include(x => x.LedgerName)
//         .Include(x => x.TicketNo)
//         .Include(x => x.TicketId);
//
//     private async Task<List<CrmMstContactBookDto>> FetchDataFromDb(AllContactBookQuery request, CancellationToken cancellationToken)
//     {
//         var filter = Builders<CrmMstContactBookEntity>.Filter.Ne(x => x.ContactBookId, null);
//         var projection = CreateProjection();
//
//         // Get the total count of documents
//         _count = await applicationDbContext.CrmMstContactBook.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
//
//         // Fetch the paginated data
//         var contactBookEntities = await applicationDbContext.CrmMstContactBook
//             .Find(filter)
//             .Project<CrmMstContactBookEntity>(projection)
//             .Skip((request.PageNumber - 1) * request.PageSize)
//             .Limit(request.PageSize)
//             .ToListAsync(cancellationToken);
//
//         var contactBooks = ConvertEntitiesToDto(contactBookEntities);
//        // cacheService.Set("contactBook", contactBooks, TimeSpan.FromMinutes(10));
//
//         return contactBooks;
//     }
//
//     private List<CrmMstContactBookDto> ConvertEntitiesToDto(List<CrmMstContactBookEntity> contactBookEntities) => contactBookEntities.Select(x => new CrmMstContactBookDto
//     {
//         ContactBookId = x.ContactBookId,
//         ContactNo = x.CommunicationDetail,
//         ContactPersonName = x.ContactPersonName,
//         ContactPersonId = x.ContactPersonId,
//         ContactRowId = x.ContactRowId,
//         CompanyRowId = x.CompanyRowId,
//         TicketNo = x.TicketNo,
//         TicketId = x.TicketId,
//         OrganizationName = x.OrganizationName,
//         OrganizationId = x.OrganizationId,
//         TicketLastActivity = x.LastActivityTypeId,
//         TicketLastStatus = x.LastActivityStatusId
//     }).ToList();
//
//     private async Task<PaginatedList<CrmMstContactBookDto>> PaginateData(List<CrmMstContactBookDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
//     {
//         return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
//     }
// }


using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Contact;
using MediatR;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AvinyeCrm.Support.Application.Features.ContactBook.Queries.GetAll;

public class AllContactBookQuery : IRequest<PaginatedList<CrmMstContactBookDto>>
{
    public string? SearchColumn { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

internal class AllContactBookQueryHandler(
    ICrMDbContext applicationDbContext,
    IMapper mapper,
    ICacheService cacheService)
    : IRequestHandler<AllContactBookQuery, PaginatedList<CrmMstContactBookDto>>
{
    private readonly IMapper _mapper = mapper;
    private long _count = 0;

    public async Task<PaginatedList<CrmMstContactBookDto>> Handle(AllContactBookQuery request, CancellationToken cancellationToken)
    {
        // var contactBooks = cacheService.Get<List<CrmMstContactBookDto>>("contactBook") ?? await FetchDataFromDb(request, cancellationToken);
        var contactBooks = await FetchDataFromDb(request, cancellationToken);
        return await PaginateData(contactBooks, request.PageNumber, request.PageSize, cancellationToken);
    }

    private ProjectionDefinition<CrmMstContactBookEntity> CreateProjection() => Builders<CrmMstContactBookEntity>.Projection
        .Include(x => x.ContactBookId)
        .Include(x => x.CommunicationDetail)
        .Include(x => x.ContactPersonName)
        .Include(x => x.OrganizationName)
        .Include(x => x.OrganizationId)
        .Include(x => x.ContactPersonId)
        .Include(x => x.LedgerId)
        .Include(x => x.LedgerName)
        .Include(x => x.TicketNo)
        .Include(x => x.TicketId);

    private async Task<List<CrmMstContactBookDto>> FetchDataFromDb(AllContactBookQuery request, CancellationToken cancellationToken)
    {
        var filter = Builders<CrmMstContactBookEntity>.Filter.Ne(x => x.ContactBookId, null);
        var projection = CreateProjection();

        // Get the total count of documents
        _count = await applicationDbContext.CrmMstContactBook.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        // Fetch the paginated data
        var contactBookEntities = await applicationDbContext.CrmMstContactBook
            .Find(filter)
            .Project<CrmMstContactBookEntity>(projection)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Limit(request.PageSize)
            .ToListAsync(cancellationToken);

        var contactBooks = ConvertEntitiesToDto(contactBookEntities);
        //cacheService.Set("contactBook", contactBooks, TimeSpan.FromMinutes(10));

        return contactBooks;
    }

    private List<CrmMstContactBookDto> ConvertEntitiesToDto(List<CrmMstContactBookEntity> contactBookEntities) => contactBookEntities.Select(x => new CrmMstContactBookDto
    {
        ContactBookId = x.ContactBookId,
        ContactNo = x.CommunicationDetail,
        ContactPersonName = x.ContactPersonName,
        ContactPersonId = x.ContactPersonId,
        ContactRowId = x.ContactRowId,
        CompanyRowId = x.CompanyRowId,
        TicketNo = x.TicketNo,
        TicketId = x.TicketId,
        OrganizationName = x.OrganizationName,
        OrganizationId = x.OrganizationId,
        TicketLastActivity = x.LastActivityTypeId,
        TicketLastStatus = x.LastActivityStatusId
    }).ToList();

    private async Task<PaginatedList<CrmMstContactBookDto>> PaginateData(List<CrmMstContactBookDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        return await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, _count, cancellationToken);
    }
}
