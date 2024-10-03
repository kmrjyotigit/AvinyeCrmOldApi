using System.Text.Json;
using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.WhatsAppMessage;
using AvinyeCrm.Support.Domain.Entity.Whatsapp;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.WhatsAppMessage.Queries.GetAllRecord;

public class MessageDetailQuery : IRequest<PaginatedList<WhatsAppMessageDetailDto>>
{
    public string? SearchColoum { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;

    internal class MessageDetailQueryHandler : IRequestHandler<MessageDetailQuery, PaginatedList<WhatsAppMessageDetailDto>>
    {
        private readonly ICrMDbContext _applicationDbContext;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ICacheService _cacheService;
        private long _count = 0;

        public MessageDetailQueryHandler(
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

        public async Task<PaginatedList<WhatsAppMessageDetailDto>> Handle(MessageDetailQuery request, CancellationToken cancellationToken)
        {
            var filterBuilder = Builders<WhatsappMessageLogEntity>.Filter;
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
                                                         filterBuilder.Regex("MessagesFrom", new BsonRegularExpression(searchValue, "i")),
                                                         filterBuilder.Regex("MessageTextBody", new BsonRegularExpression(searchValue, "i"))
                                                     ),
                                                     "messages_from" => filterBuilder.Regex("MessagesFrom", new BsonRegularExpression(searchValue, "i")),
                                                     "message_text_body" => filterBuilder.Regex("MessageTextBody", new BsonRegularExpression(searchValue, "i")),
                                                     _ => filters
                                                 })
                    {
                        filters = filterBuilder.And(filters, searchFilter);
                    }
                }
            }
            var messageProjection = Builders<WhatsappMessageLogEntity>.Projection.Expression(message => new
            {
                message.MessagesId,
                message.MessagesFrom,
                message.MessageTextBody,
                message.CreatedOn,
                message.IsRead,
                message.IsDeliver,
            });
            var WhatsappMessageLog = await _applicationDbContext.WhatsAppMessageLog.AsQueryable().ToListAsync(cancellationToken);
            var query = from messageLogEntity in WhatsappMessageLog
                        select new WhatsAppMessageDetailDto
                        {
                            Message = messageLogEntity.MessageText,
                            MessageTime = messageLogEntity.MessageTime,
                            MessageFrom = messageLogEntity.MessageFrom,
                            MessageType = messageLogEntity.MessageType,
                            MessageSource = messageLogEntity.MessageSource,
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
