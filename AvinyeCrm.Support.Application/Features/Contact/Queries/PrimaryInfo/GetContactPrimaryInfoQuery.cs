using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.Contact;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Queries.PrimaryInfo
{
    public class ContactPrimaryInfoQuery : IRequest<CrmContactPrimaryInfoDto>
    {
        public required string ContactId { get; init; }
        internal class ContactPrimaryInfoQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<ContactPrimaryInfoQuery, CrmContactPrimaryInfoDto>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<CrmContactPrimaryInfoDto> Handle(ContactPrimaryInfoQuery request, CancellationToken cancellationToken)
            {
                var crmContactPrimaryInfo = applicationDbContext.CrmMstContact.AsQueryable()
                    .Where(x => x.ContactId == request.ContactId).Select(x => new CrmContactPrimaryInfoDto
                    {
                        FirstName = x.FirstName,
                        PrimaryMobileNo = x.PrimaryMobileNo,
                        PrimaryPhoneNo = x.PrimaryPhoneNo,
                        PrimaryEmailId = x.PrimaryEmailId,
                        PrimarySkypeId = x.PrimarySkypeId,
                        ContactId = x.ContactId
                    }).FirstOrDefault();
            return crmContactPrimaryInfo;


            }
        }
    }
}
