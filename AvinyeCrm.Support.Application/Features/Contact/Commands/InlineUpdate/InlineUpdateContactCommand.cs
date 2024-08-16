using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.InlineUpdate
{
    public class InlineUpdateContactCommand : IRequest<ApiResponse<string>>
    {
        /// <summary>
        /// Gets or sets the contact global ID.
        /// </summary>
        public required string ContactGlobalId { get; set; }
        public required string  FieldName { get; set; }
        public string? FieldId { get; set; }

        /// <summary>
        /// Represents the value of a field in the context of an InlineUpdateContactCommand.
        /// </summary>
        public required string FieldValue { get; set; }

        /// <summary>
        /// Represents the entity that indicates the modifier of an object.
        /// </summary>
        public string? ModifiedBy { get; set; }

        /// Represents a command handler for inline updating a contact.
        /// /
        internal class InlineUpdateContactCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<InlineUpdateContactCommand, ApiResponse<string>>
        {
            /// <summary>
            /// Represents an instance of the IMapper interface from the AutoMapper library.
            /// Used to map one object to another object using predefined mappings.
            /// </summary>
            private readonly IMapper _mapper = mapper;

            public async Task<ApiResponse<string>> Handle(InlineUpdateContactCommand request, CancellationToken cancellationToken)
            {
                var client = new MongoClient(applicationDbContext.ConnectionStrings);
                var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
                session.StartTransaction();
                try
                {
                    var filterContact = Builders<CrmMstContactEntity>.Filter
                        .Eq(x => x.ContactId, request.ContactGlobalId);
                    if (filterContact != null)
                    {
                        
                        switch (request.FieldName)
                        {
                            case "NAME":
                                var updateContact = Builders<CrmMstContactEntity>.Update
                                .Set(x => x.FirstName, request.FieldValue);
                                await applicationDbContext.CrmMstContact.UpdateOneAsync(session, filterContact,
                                    updateContact,
                                    cancellationToken: cancellationToken);
                                break;
                            case "ORGANIZATION_NAME":
                                var updateOrganization = Builders<CrmMstContactEntity>.Update
                                    .Set(x => x.OrganizationId, request.FieldValue);
                                await applicationDbContext.CrmMstContact.UpdateOneAsync(session, filterContact,
                                    updateOrganization,
                                    cancellationToken: cancellationToken);
                                break;
                            case "PRIMARY_MOBILE_NO":
                                var updateMobileNo= Builders<CrmMstContactEntity>.Update
                                    .Set(x => x.PrimaryMobileNo, request.FieldValue);
                                await applicationDbContext.CrmMstContact.UpdateOneAsync(session, filterContact,
                                    updateMobileNo,
                                    cancellationToken: cancellationToken);
                                break;
                            case "PROFESSION":
                                var profession =
                                    applicationDbContext.CrmMstProfession
                                        .AsQueryable().FirstOrDefault(x => x.ProfessionId == request.FieldValue);
                                var updateProfession = Builders<CrmMstContactEntity>.Update
                                    .Set(x => x.ProfessionId, profession?.ProfessionId);

                                await applicationDbContext.CrmMstContact.UpdateOneAsync(session, filterContact,
                                    updateProfession,
                                    cancellationToken: cancellationToken);
                                break;
                            case "BUSINESS_TYPE":
                                var businessType =
                                    applicationDbContext.CrmMstBusinessType
                                        .AsQueryable().FirstOrDefault(x => x.BusinessTypeId == request.FieldValue);
                                var updateBusinessType = Builders<CrmMstContactEntity>.Update
                                    .Set(x => x.BusinessTypeId, businessType?.BusinessTypeId);

                                await applicationDbContext.CrmMstContact.UpdateOneAsync(session, filterContact,
                                    updateBusinessType,
                                    cancellationToken: cancellationToken);
                                break;
                        }
                       
                    }
                   
                    
                    await session.CommitTransactionAsync(cancellationToken);
                    return new ApiResponse<string>(request.ContactGlobalId.ToString(),
                        "Record Update successfully");
                }
                catch (Exception e)
                {
                    return new ApiResponse<string>(request.ContactGlobalId.ToString(),
                        "Record Update successfully");
                }
               
            }
        }
    }
}
