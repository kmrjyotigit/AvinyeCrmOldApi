using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.Budget.Commands.Create
{
    public  class CreateBudgetCommand : IRequest<ApiResponse<string>>
    {
        public string? OfflineId { get; set; }
        public decimal BudgetMinimum { get; set; } = 0;
        public decimal BudgetMaximum { get; set; } = 0;
        public byte IsActive { get; set; } = 1;
        public byte IsDeleted { get; set; } = 0;
        public string? CreatedBy { get; set; }
        public string? SessionId { get; set; }
        public string BudgetId = Guid.NewGuid().ToString();
        internal class CreateBudgetCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateBudgetCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateBudgetCommand request,
                CancellationToken cancellationToken)
            {
                    var budget = mapper.Map<CrmMstBudgetEntity>(request);
                    var client = new MongoClient(applicationDbContext.ConnectionStrings);
                    var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                    session.StartTransaction();
                    try
                    {
                        await applicationDbContext.CrmMstBudget.InsertOneAsync(session, budget,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(budget.BudgetId.ToString(), "Record Save successfully");
                    }
                    catch (Exception ex)
                    {
                        await session.AbortTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(ex.Message, "Error");
                    }
                
            }
        }
    }
}
