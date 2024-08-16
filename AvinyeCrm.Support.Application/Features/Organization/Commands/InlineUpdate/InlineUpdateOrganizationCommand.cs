using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Organization.Commands.InlineUpdate
{
    
    public class InlineUpdateOrganizationCommand : IRequest<ApiResponse<string>>
    {
        public required string OrganizationId { get; set; }
        public required string FieldName { get; set; }
        public string? FieldId { get; set; }
        public required string FieldValue { get; set; }
        public string? ModifiedBy { get; set; }
        internal class InlineUpdateOrganizationCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<InlineUpdateOrganizationCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<ApiResponse<string>> Handle(InlineUpdateOrganizationCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {

                    var filterOrganization = Builders<CrmMstOrganizationEntity>.Filter.Eq("organization_global_id",request.OrganizationId);
                    var result = applicationDbContext.CrmMstOrganization.Find(filterOrganization).FirstOrDefault();
                    if (result != null)
                    {
                        if (filterOrganization != null)
                        {
                            switch (request.FieldName)
                            {
                                case "ORGANIZATION":
                                    var updateName = Builders<CrmMstOrganizationEntity>.Update
                                        .Set(x => x.OrganizationName, request.FieldValue);
                                    await applicationDbContext.CrmMstOrganization.UpdateOneAsync(session, filterOrganization,
                                        updateName,
                                        cancellationToken: cancellationToken);
                                    break;
                                case "OWNER":
                                    var updateContact = Builders<CrmMstOrganizationEntity>.Update
                                        .Set(x => x.OwnerName, request.FieldValue);
                                    await applicationDbContext.CrmMstOrganization.UpdateOneAsync(session, filterOrganization,
                                        updateContact,
                                        cancellationToken: cancellationToken);
                                    break;
                                case "PRIMARYMOBILENO":
                                    var updateMobile = Builders<CrmMstOrganizationEntity>.Update
                                        .Set(x => x.PrimaryMobileNo, request.FieldValue);
                                    await applicationDbContext.CrmMstOrganization.UpdateOneAsync(session, filterOrganization,
                                        updateMobile,
                                        cancellationToken: cancellationToken);
                                    break;
                                case "BUSINESSTRADE":
                                    var businessTrade =
                                        applicationDbContext.CrmMstBusinessTrade
                                            .AsQueryable().FirstOrDefault(x => x.BusinessTradeId == request.FieldId);
                                    var updateBusinessTrade = Builders<CrmMstOrganizationEntity>.Update
                                        .Set(x => x.BusinessTradeId,businessTrade?.BusinessTradeId)
                                        .Set(x=>x.BusinessTradeId,businessTrade?.BusinessTrade);
                                    await applicationDbContext.CrmMstOrganization.UpdateOneAsync(session, filterOrganization,
                                        updateBusinessTrade,
                                        cancellationToken: cancellationToken);
                                    break;
                                case "BUSINESSTYPE":

                                    var updateBusinessType = Builders<CrmMstOrganizationEntity>.Update
                                        .Set(x => x.BusinessTypeId,request.FieldId)
                                        .Set(x=>x.BusinessTypeId,request.FieldValue);
                                    await applicationDbContext.CrmMstOrganization.UpdateOneAsync(session, filterOrganization,
                                        updateBusinessType,
                                        cancellationToken: cancellationToken);
                                    break;
                                case "LOCATION":
                                    var updateLocation = Builders<CrmMstOrganizationEntity>.Update
                                        .Set(x => x.Location, request.FieldValue);
                                    await applicationDbContext.CrmMstOrganization.UpdateOneAsync(session, filterOrganization,
                                        updateLocation,
                                        cancellationToken: cancellationToken);
                                    break;
                                case "PINCODE":
                                    var updatePincode = Builders<CrmMstOrganizationEntity>.Update
                                        .Set(x => x.PinCode, request.FieldValue);
                                    await applicationDbContext.CrmMstOrganization.UpdateOneAsync(session, filterOrganization,
                                        updatePincode,
                                        cancellationToken: cancellationToken);
                                    break;
                            }
                            await session.CommitTransactionAsync(cancellationToken);
                            return new ApiResponse<string>(request.OrganizationId,
                                "Record Update successfully");
                        }
                        else
                        {
                            return new ApiResponse<string>(request.OrganizationId.ToString(),
                                "CONTACT-FOUND");
                        }
                    }
                    else
                    {
                        return new ApiResponse<string>("Not Found", "Error");
                    }
                }
                catch (Exception ex)
                {
                    return new ApiResponse<string>(ex.Message, "Error");
                }
            }
        }
    }
}
