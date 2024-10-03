using AutoMapper;
using AvinyeCrm.Support.Application.Features.Management.ServiceStop.Commands.Add;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Management.ServiceSpam.Commands.Add
{
    public  class CreateServiceSpamCommand : IRequest<ApiResponse<string>>
    {
        public string? MobileNo { get; set; }
        public string? SessionId { get; set; }
        public string? CreatedBy { get; set; }
        internal class CreateServiceSpamCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<CreateServiceSpamCommand, ApiResponse<string>>
        {
            public async Task<ApiResponse<string>> Handle(CreateServiceSpamCommand request,
                CancellationToken cancellationToken)
            {
                    var client = new MongoClient(applicationDbContext.ConnectionStrings);
                    var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                    session.StartTransaction();
                    try
                    {
                        var contactStatus = await applicationDbContext.CrmMstContactBook.Find(x => x.CommunicationDetail == request.MobileNo)
                            .FirstOrDefaultAsync(cancellationToken: cancellationToken);
                        if (contactStatus == null)
                        {
                            string contactBookId = Guid.NewGuid().ToString();
                            var crmMstContactBookEntity = new CrmMstContactBookEntity
                            {
                                ContactBookId = contactBookId,
                                CommunicationDetail = request.MobileNo,
                                CommunicationType = "e7a18059-73ca-4254-aea9-69a199afb818",
                                SessionId = request.SessionId,
                                CreatedBy = request.CreatedBy,
                                CreatedOn = DateTime.Now,
                                SpamStatus = "YES"
                            };
                            await applicationDbContext.CrmMstContactBook.InsertOneAsync(session,
                                crmMstContactBookEntity, cancellationToken: cancellationToken);
                        }
                        else
                        {
                            var filterContactBook = Builders<CrmMstContactBookEntity>.Filter.Eq(x => x.CommunicationDetail, request.MobileNo);
                            var updateContactBook = Builders<CrmMstContactBookEntity>.Update.Set(x => x.SpamStatus, "YES");
                            await applicationDbContext.CrmMstContactBook.UpdateOneAsync(session, filterContactBook,
                                updateContactBook, cancellationToken: cancellationToken);
                        }

                        await session.CommitTransactionAsync(cancellationToken);
                        return new ApiResponse<string>(request.MobileNo, "SAVE", "Ticket Created Successfully", "SUCCESS");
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
