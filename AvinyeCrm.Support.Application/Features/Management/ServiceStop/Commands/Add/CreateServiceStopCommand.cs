using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.ServiceStop.Commands.Add
{
    public  class CreateServiceStopCommand : IRequest<ApiResponse<string>>
    {
        public string? OrganizationId { get; set; }
        public string? ServiceStopBy { get; set; }
        public DateTime? ServiceStopDate { get; set; }
        public string? ServiceStopReason { get; set; }
        public string? ServiceStopRemarks { get; set; }
        public string? ServiceStopActionType { get; set; }
        public string?SessionId { get; set; }
        private string? ServiceStopLogId = Guid.NewGuid().ToString();
        internal class CreateServiceStopCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateServiceStopCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateServiceStopCommand request,
                CancellationToken cancellationToken)
            {
                
                    var serviceStop = mapper.Map<ServiceStopEntity>(request);
                    var client = new MongoClient(applicationDbContext.ConnectionStrings);
                    var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                    session.StartTransaction();
                    try
                    {
                        await applicationDbContext.ServiceStop.InsertOneAsync(session, serviceStop,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(serviceStop.ServiceStopLogId?.ToString(), "Record Save successfully");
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
