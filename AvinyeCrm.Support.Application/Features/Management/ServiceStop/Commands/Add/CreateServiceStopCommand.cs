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
        public string? ServiceStopReason { get; set; }
        public string? ServiceStopRemarks { get; set; }
        public string? ServiceStopActionType { get; set; }
        public string?SessionId { get; set; }
        internal class CreateServiceStopCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateServiceStopCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateServiceStopCommand request,
                CancellationToken cancellationToken)
            {
                
                    var serviceStop = mapper.Map<ServiceStopEntity>(request);
                    serviceStop.ServiceStopLogId = Guid.NewGuid().ToString();
                    serviceStop.ServiceStopDate = DateTime.Now;
                    var client = new MongoClient(applicationDbContext.ConnectionStrings);
                    var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                    session.StartTransaction();
                    try
                    {   serviceStop.ServiceStopLogId=Guid.NewGuid().ToString();
                        await applicationDbContext.ServiceStop.InsertOneAsync(session, serviceStop,
                            cancellationToken: cancellationToken);
                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(serviceStop.ServiceStopLogId, "SAVE", "Ticket Created Successfully", "SUCCESS");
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
