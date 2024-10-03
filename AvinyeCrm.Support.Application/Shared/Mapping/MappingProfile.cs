using AutoMapper;
using AvinyeCrm.Support.Application.Features.Address.Commands.Create;
using AvinyeCrm.Support.Application.Features.Contact.Commands.QucikContact;
using AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Commands.Create;
using AvinyeCrm.Support.Application.Features.Management.ServiceStop.Commands.Add;
using AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.BusinessType.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.ContactGroup.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.ContactType.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.Department.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.Designation.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.Industry.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.LeadSource.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.LeadType.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.Profession.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Create;
using AvinyeCrm.Support.Application.Features.Master.SupportChildCategory.Commands.Create;
using AvinyeCrm.Support.Application.Features.Organization.Commands.QucikOrganization;
using AvinyeCrm.Support.Application.Features.PrioritySupport.Commands.Create;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;

namespace AvinyeCrm.Support.Application.Shared.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //CreateMap<CreateLeadSourceCommand, dbo_CrmMstLeadSource>().
            //    ForMember(destination => destination.ProductDescription, source => source.MapFrom(src => src.ProductRemarks)).ReverseMap();
            // CreateMap<CreateBudgetCommand, CrmMstBudgetEntity>().ReverseMap();
             CreateMap<CreateBusinessTradeCommand, CrmMstBusinessTradeEntity>().ReverseMap();
             CreateMap<CreateBusinessTypeCommand, CrmMstBusinessTypeEntity>().ReverseMap();
             CreateMap<CreateOrganizationTypeCommand, CrmMstOrganizationTypeEntity>().ReverseMap();
             CreateMap<CreateOrganizationCategoryCommand, CrmMstOrganizationCategoryEntity>().ReverseMap();
             CreateMap<CreateContactGroupCommand, CrmMstContactGroupEntity>().ReverseMap();
             CreateMap<CreateContactTypeCommand, CrmMstContactTypeEntity>().ReverseMap();
             CreateMap<CreateLeadSourceCommand, CrmMstLeadSourceEntity>().ReverseMap();
             CreateMap<CreateLeadTypeCommand, CrmMstLeadTypeEntity>().ReverseMap();
             CreateMap<CreateProfessionCommand, CrmMstProfessionEntity>().ReverseMap();
             CreateMap<CreateQuickOrganizationCommand, CrmMstOrganizationEntity>().ReverseMap();
             CreateMap<CreateQuickContactCommand, CrmMstContactEntity>().ReverseMap();
             CreateMap<CreateAddressCommand, CrmAddressDetailEntity>().ReverseMap();
             CreateMap<CreateSupportCategoryCommand, CrmMstSupportCategoryEntity>().ReverseMap();
            // CreateMap<CreateSupportGroupCommand, CrmMstSupportGroupEntity>().ReverseMap();
            // CreateMap<CreateSupportTypeCommand, CrmMstSupportTypeEntity>().ReverseMap();
              CreateMap<CreateSystemUserCommand, MstSystemUserEntity>().ReverseMap();
              CreateMap<CreateSupportChildCategoryCommand, CrmMstSupportChildCategoryEntity>().ReverseMap();
              CreateMap<CreateDepartmentCommand, CrmMstDepartmentEntity>().ReverseMap();
              CreateMap<CreateDesignationCommand, CrmMstDesignationEntity>().ReverseMap();
              CreateMap<CreateOrganizationGroupCommand, CrmMstOrganizationGroupEntity>().ReverseMap();

            CreateMap<CreateIndustryCommand, CrmMstIndustryEntity>().ReverseMap();
            CreateMap<CreateServiceStopCommand, ServiceStopEntity>().ReverseMap();
            CreateMap<CreatePrioritySupportCommand, CrmSupportPriorityEntity>().ReverseMap();



        }
    }

}
