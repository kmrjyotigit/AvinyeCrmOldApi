
/*
using System.Text.Json;
using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.SupportActivity;
using AvinyeCrm.Support.Domain.Dto.WhatsAppMessage;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SupportActivity;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using AvinyeCrm.Support.Domain.Entity.WhatsAppMessage;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.WhatsAppMessage.Queries.GetAll;

public class AllWhatsAppMessageQuery : IRequest<PaginatedList<WhatsAppMessageDetailDto>>
{
    public string? SearchColoum { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;

    internal class AllWhatsAppMessageQueryHandler : IRequestHandler<AllWhatsAppMessageQuery, PaginatedList<WhatsAppMessageDetailDto>>
    {
        private readonly ICrMDbContext _applicationDbContext;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ICacheService _cacheService;
        private long _count = 0;

        public AllWhatsAppMessageQueryHandler(
            ICrMDbContext applicationDbContext,
            IMapper mapper,
            IMemoryCache cache,
            ICacheService cacheService)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
            _cache = cache;
            _cacheService = cacheService;
        }

        public async Task<PaginatedList<WhatsAppMessageDetailDto>> Handle(AllWhatsAppMessageQuery request, CancellationToken cancellationToken)
        {
            var filterBuilder = Builders<CrmSupportTicketEntity>.Filter;
            var filters = filterBuilder.Empty;





            var query = from WhatsAppMessage in WhatsAppMessageLog


                        select new WhatsAppMessageDetailDto
                        {
                            Message = WhatsAppMessage.message,
                        };



            _count = query.Count();

            var pagedResult = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return await pagedResult.AsQueryable()
                .PaginatedListAsync(request.PageNumber, request.PageSize, _count, cancellationToken);
        }
    }
}
*/


using System.Text.Json;
using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.WhatsAppMessage;
using AvinyeCrm.Support.Domain.Entity.WhatsAppMessage;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.WhatsAppMessage.Queries.GetAll;

public class AllWhatsAppMessageQuery : IRequest<PaginatedList<WhatsAppMessageDetailDto>>
{
    public string? filterReference { get; init; }
    public string? searchColoum { get; init; }

    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;

    internal class AllWhatsAppMessageQueryHandler : IRequestHandler<AllWhatsAppMessageQuery, PaginatedList<WhatsAppMessageDetailDto>>
    {
        private readonly ICrMDbContext _applicationDbContext;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ICacheService _cacheService;

        public AllWhatsAppMessageQueryHandler(
            ICrMDbContext applicationDbContext,
            IMapper mapper,
            IMemoryCache cache,
            ICacheService cacheService)
        {
            _applicationDbContext = applicationDbContext;
            _mapper = mapper;
            _cache = cache;
            _cacheService = cacheService;
        }

        public async Task<PaginatedList<WhatsAppMessageDetailDto>> Handle(AllWhatsAppMessageQuery request, CancellationToken cancellationToken)
        {
            // Create a filter based on search criteria
            var filterBuilder = Builders<WhatsAppMessageLog>.Filter;
            var filters = filterBuilder.Empty;

            /*if (!string.IsNullOrEmpty(request.SearchColoum) && !string.IsNullOrEmpty(request.SearchValue))
            {*/
               // var filter = Builders<CrmMstContactGroupEntity>.Filter.Eq(x => x.ContactGroupId, request.ContactGroupId);
                filters = filterBuilder.Eq(x=>x.TicketId,request.filterReference);
            /*}*/

            // Project only necessary fields
            var projection = Builders<WhatsAppMessageLog>.Projection.Expression(x => new WhatsAppMessageDetailDto
            {
                Message = x.MessageText,
                MessageType = x.MessageType,
                MessageTime = x.MessageTime,
                MessageSource = x.MessageSource
                // Add more fields as necessary
            });

            // Build the query with filtering, sorting, and paging
            var query = _applicationDbContext.WhatsAppMessageLog
                .Find(filters)
                .Project(projection);


            var totalRecords = await query.CountDocumentsAsync(cancellationToken);
            var pagedResult = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Limit(request.PageSize)
                .ToListAsync(cancellationToken);
            return await pagedResult.AsQueryable().PaginatedListAsync(request.PageNumber, request.PageSize, totalRecords, cancellationToken);

        }
    }
}
