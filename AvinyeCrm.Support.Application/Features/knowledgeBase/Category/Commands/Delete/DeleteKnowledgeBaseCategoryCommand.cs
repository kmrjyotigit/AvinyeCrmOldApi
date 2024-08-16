using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.KnowledgeBase;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Commands.Delete
{
    public class DeleteKnowledgeBaseCategoryCommand : IRequest<ApiResponse<string>>
    {
        public string? DeletedBy { get; set; }
        public string? SessionId { get; set; }
        public required string KnowledgeBaseCategoryId { get; set; }
        internal class DeleteKnowledgeBaseCategoryCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<DeleteKnowledgeBaseCategoryCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<string>> Handle(DeleteKnowledgeBaseCategoryCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterBuilder = Builders<CrmMstKnowledgeBaseCategoryEntity>.Filter;
                    var filter1 = filterBuilder.Eq(x => x.KnowledgeBaseCategoryId, request.KnowledgeBaseCategoryId);
                    var combinedFilter = filterBuilder.And(filter1);
                    var filter =
                        applicationDbContext.CrmMstKnowledgeBaseCategory.Find(combinedFilter).ToListAsync(cancellationToken: cancellationToken).Result;

                        var filterBusinessType = Builders<CrmMstKnowledgeBaseCategoryEntity>.Filter
                            .Eq(x => x.KnowledgeBaseCategoryId, request.KnowledgeBaseCategoryId);
                        var result =
                            await applicationDbContext.CrmMstKnowledgeBaseCategory.DeleteOneAsync(filterBusinessType,
                                cancellationToken);
                        return new ApiResponse<string>(request.KnowledgeBaseCategoryId.ToString(),
                            "Record Update successfully");

                }
                catch (Exception ex)
                {
                    return new ApiResponse<string>(ex.Message, "Error");
                }
            }
        }
    }
}
