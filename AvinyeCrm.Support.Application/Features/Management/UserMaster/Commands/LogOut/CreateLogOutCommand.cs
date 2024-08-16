using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.LogOut
{
    public  class CreateLogOutCommand : IRequest<ApiResponse<string>>
    {
        public string? UserId { get; set; }
        public string?SessionId { get; set; }
        internal class CreateLogOutCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateLogOutCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateLogOutCommand request,
                CancellationToken cancellationToken)
            {
                    var client = new MongoClient(applicationDbContext.ConnectionStrings);
                    var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                    session.StartTransaction();
                    try
                    {

                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(userDetail.UserId?.ToString(), "Record Save successfully");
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
