using System.Collections;
using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Queries.ContactPerson;
using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityStatus;
using AvinyeCrm.Support.Application.Features.Utility.Queries.LastActivityType;
using AvinyeCrm.Support.Application.Features.Utility.Queries.Organization;
using AvinyeCrm.Support.Application.Features.Utility.Queries.UserDetail;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.ProfileBind
{
    public class SupportTicketProfileDetailQuery : IRequest<CrmSupportTicketProfileDetailDto>
    {
        public required string TicketId { get; init; }

        internal class SupportTicketDashboardHeaderQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper,ICacheService _cacheService)
            : IRequestHandler<SupportTicketProfileDetailQuery, CrmSupportTicketProfileDetailDto>
        {

            private readonly IMapper _mapper = mapper;
            public Task<CrmSupportTicketProfileDetailDto> Handle(SupportTicketProfileDetailQuery request, CancellationToken cancellationToken)
            {
                CrmLastActivityTypeUtility crmLastActivityTypeUtility = new CrmLastActivityTypeUtility(_cacheService);
                ManagementSystemUserUtility managementSystemUserUtility = new ManagementSystemUserUtility();
                CrmMstContactPersonUtility crmMstContactPersonUtility = new CrmMstContactPersonUtility();
                CrmMstOrganizationUtility crmMstOrganizationUtility = new CrmMstOrganizationUtility();
                CrmLastActivityStatusUtility crmLastActivityStatusUtility = new CrmLastActivityStatusUtility();
                CrmSupportTicketCountStaticsDetail crmSupportTicketCountStaticsDetail =
                    new CrmSupportTicketCountStaticsDetail();
                CrmSupportTicketProfileDetailDto crmSupportTicketProfileDetailDto =
                    new CrmSupportTicketProfileDetailDto();

                var crmMstContactCollection = applicationDbContext.CrmSupportTicket.AsQueryable().Select(x=>new
                {
                    x.OrganizationId, x.ContactPersonId,x.TicketId,x.SupportDuration,x.CallReceived,x.MessageReceived,x.ExecutiveCallNotConnected,x.ExecutiveCallBack,x.ExecutiveMessageReminderSend
                }).FirstOrDefault(x => x.TicketId==request.TicketId);
                if (!string.IsNullOrEmpty(crmMstContactCollection?.OrganizationId))
                {
                    var crmSupportTicketOrganizationProfileDetail = applicationDbContext.CrmMstOrganization
                        .AsQueryable().Where(x => x.OrganizationId == crmMstContactCollection.OrganizationId).Select(x =>
                            new CrmSupportTicketOrganizationProfileDetail
                            {
                                OrganizationName = x.OrganizationName,
                                OwnerName = x.OwnerName,
                                Location = x.Location,
                                PinCode = x.PinCode,
                                PrimaryMobileNo = x.PrimaryMobileNo,
                                PrimaryEmailId = x.PrimaryEmailId
                                //  x.OrganizationName,x.OwnerName,x.Location,x.PinCode,x.PrimaryEmailId,x.PrimaryMobileNo,x.PrimaryPhoneNo
                            }).FirstOrDefault();
                    crmSupportTicketProfileDetailDto.CrmSupportTicketOrganizationProfileDetail =
                        crmSupportTicketOrganizationProfileDetail;
                }
                if (!string.IsNullOrEmpty(crmMstContactCollection?.ContactPersonId))
                {
                    string designation = string.Empty;
                    string profession = string.Empty;
                    var crmSupportTicketContactProfileDetail = applicationDbContext.CrmMstContact
                        .AsQueryable().Where(x => x.ContactId == crmMstContactCollection.ContactPersonId).Select(x =>
                            new
                            {
                                x.FirstName,x.ProfessionId,x.DesignationId,x.DepartmentId,x.PrimaryEmailId,x.PrimaryMobileNo
                            }).FirstOrDefault();
                    if (!string.IsNullOrEmpty(crmSupportTicketContactProfileDetail?.DesignationId))
                    {
                        designation = "";
                    }
                    if (!string.IsNullOrEmpty(crmSupportTicketContactProfileDetail?.ProfessionId))
                    {
                        profession = "";
                    }

                    CrmSupportTicketContactProfileDetail supportTicketContactProfileDetail =
                        new CrmSupportTicketContactProfileDetail();
                    supportTicketContactProfileDetail.PrimaryMobileNo =
                        crmSupportTicketContactProfileDetail?.PrimaryMobileNo;
                    supportTicketContactProfileDetail.FirstName =
                        crmSupportTicketContactProfileDetail?.FirstName;
                    supportTicketContactProfileDetail.Designation =
                        designation;
                    supportTicketContactProfileDetail.Profession =
                        profession;
                    supportTicketContactProfileDetail.PrimaryEmailId =
                        crmSupportTicketContactProfileDetail?.PrimaryEmailId;
                    crmSupportTicketProfileDetailDto.CrmSupportTicketContactProfileDetail =
                        supportTicketContactProfileDetail;
                }

                string? workingHour;
                if (crmMstContactCollection?.SupportDuration is >= 60)
                {
                    workingHour=(crmMstContactCollection?.SupportDuration / 60).ToString()+" - H";
                }
                else
                {
                    workingHour=crmMstContactCollection?.SupportDuration.ToString() +" - M";
                }

                crmSupportTicketCountStaticsDetail.TotalSpendTime = workingHour;
                crmSupportTicketCountStaticsDetail.CallReceived =crmMstContactCollection?.CallReceived is null or 0 ? 0:crmMstContactCollection?.CallReceived ;
                ;
                crmSupportTicketCountStaticsDetail.MessageReceived =crmMstContactCollection?.MessageReceived is null or 0 ?0:crmMstContactCollection?.CallReceived ;
                crmSupportTicketCountStaticsDetail.ExecutiveCallNotPick =crmMstContactCollection?.ExecutiveCallNotConnected is null or 0 ?  0:crmMstContactCollection?.ExecutiveCallNotConnected;
                crmSupportTicketCountStaticsDetail.ExecutiveCallBack =crmMstContactCollection?.ExecutiveCallBack is null or 0 ?  0:crmMstContactCollection?.ExecutiveCallBack;
                crmSupportTicketCountStaticsDetail.ExecutiveMessageReminderSend =crmMstContactCollection?.ExecutiveMessageReminderSend is null or 0 ?  0:crmMstContactCollection?.ExecutiveMessageReminderSend;
                crmSupportTicketProfileDetailDto.CrmSupportTicketCountStaticsDetail =
                    crmSupportTicketCountStaticsDetail;
                return Task.FromResult(crmSupportTicketProfileDetailDto);
            }
        }
    }
}
