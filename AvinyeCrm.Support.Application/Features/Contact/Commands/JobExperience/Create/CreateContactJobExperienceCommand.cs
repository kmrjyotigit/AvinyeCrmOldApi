using AutoMapper;
using AvinyeCrm.Support.Application.Features.Utility.Audit;
using AvinyeCrm.Support.Application.Features.Utility.SessionManagement.DatabaseSession;
using AvinyeCrm.Support.Application.Features.Utility.SystemSettings;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Entity.Contact;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.JobExperience.Create;

public class CreateContactJobExperienceCommand :IRequest<ApiResponse<string>>
{
         public string? OrganizationId { get; set; }
         public string? ContactPersonId { get; set; }
         public string? DesignationId { get; set; }
         public string? DepartmentId { get; set; }
         public string? ProfessionId { get; set; }
         public bool? IsPrimary { get; set; } = true;
         public bool? IsCurrent { get; set; } = true;
         public DateTime? JobStartDate { get; set; }
         public DateTime? JobEndDate { get; set; }
         public byte IsActive { get; set; } = 1;
         public byte IsDeleted { get; set; } = 0;
         public string? CreatedBy { get; set; }
         public DateTime? CreatedOn { get; set; } = DateTime.Now;
         public string?SessionId { get; set; }
         public readonly string ContactJobExperienceId = Guid.NewGuid().ToString();
    internal class CreateContactJobExperienceCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper,IHub sentryHub)
        : IRequestHandler<CreateContactJobExperienceCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(CreateContactJobExperienceCommand request, CancellationToken cancellationToken)
        {

            var startSession = new DatabaseSession(applicationDbContext);
            var session =await startSession.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_CONTACT_JOB_EXPERIENCE");
            var auditService = new AuditService(applicationDbContext,session);
            try
            {
                var systemCheck = new SystemSettingsSessionCheckUtility();
                var systemSessionDetails = systemCheck.CheckSystemSession(applicationDbContext, request.CreatedBy, request.SessionId);
                if (systemSessionDetails == null)
                {
                    return new ApiResponse<string>(request.SessionId, "SESSION", "Session Expired", "SESSION_EXPIRE");
                }
                var filterJobDetail = Builders<CrmContactJobExperienceEntity>.Filter
                         .Eq(x => x.ContactPersonId, request.ContactPersonId);
                     if (filterJobDetail != null)
                     {
                         var updateJobDetail = Builders<CrmContactJobExperienceEntity>.Update
                             .Set(x => x.IsCurrent, false);
                         await applicationDbContext.CrmContactJobExperience.UpdateOneAsync(session, filterJobDetail,
                             updateJobDetail,
                             cancellationToken: cancellationToken);
                     }

                     var contactDetail = applicationDbContext.CrmMstContactBook
                         .AsQueryable().FirstOrDefault(x => x.ContactPersonId == request.ContactPersonId);
                     var crmContactJobExperienceEntity = new CrmContactJobExperienceEntity
                     {
                         OrganizationId = request.OrganizationId,
                         ContactPersonId = request.ContactPersonId,
                         ContactBookId = contactDetail?.ContactBookId,
                         LedgerId = contactDetail?.LedgerId,
                         DesignationId = request.DesignationId,
                         DepartmentId = request.DepartmentId,
                         ProfessionId = request.ProfessionId,
                         IsPrimary = request.IsPrimary,
                         IsCurrent = request.IsCurrent,
                         JobStartDate = request.JobStartDate,
                         JobEndDate = request.JobEndDate,
                         ContactJobExperienceId = request.ContactJobExperienceId,
                         CompanyCode = systemSessionDetails.CompanyCode,
                         BranchCode = systemSessionDetails.BranchCode,
                         LocationCode = systemSessionDetails.LocationCode,
                         NodeCode = systemSessionDetails.NodeCode,
                         CreatedBy = request.CreatedBy,
                         CreatedOn = DateTime.Now,
                         SessionId = systemSessionDetails.SessionId

                     };
                     await applicationDbContext.CrmContactJobExperience.InsertOneAsync(session,
                         crmContactJobExperienceEntity, cancellationToken: cancellationToken);
                     await auditService.LogEntityChangesAsync(request.CreatedBy, "CREATE_CONTACT_JOB_EXPERIENCE", request.ContactPersonId??string.Empty,null, crmContactJobExperienceEntity,systemSessionDetails, cancellationToken);
                     await session.CommitTransactionAsync(cancellationToken);
                     if (crmContactJobExperienceEntity.ContactJobExperienceId != null)
                     {
                         return new ApiResponse<string>(crmContactJobExperienceEntity.ContactJobExperienceId.ToString(),
                             "SAVE","Job experience save success fully","SUCCESS");
                     }
                     else
                     {
                         await session.AbortTransactionAsync(cancellationToken);
                         return new ApiResponse<string>(null,
                             "Record No Save","Job experience save success fully","ERROR");
                     }
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                childSpan?.Finish(ex);
                return new ApiResponse<string>(string.Empty, "Error", "Something went wrong: " + ex.Message, "ERROR");
            }
        }
    }
}



// using AutoMapper;
// using AvinyeCrm.Support.Application.Shared.Interface;
// using AvinyeCrm.Support.Application.Wrappers;
// using AvinyeCrm.Support.Domain.Entity.Contact;
// using MediatR;
// using MongoDB.Driver;
//
// namespace AvinyeCrm.Support.Application.Features.Contact.Commands.JobExperience.Create
// {
//     public class CreateContactJobExperienceCommand : IRequest<ApiResponse<string>>
//     {
//         public string? OrganizationId { get; set; }
//         public string? ContactPersonId { get; set; }
//         public string? DesignationId { get; set; }
//         public string? DepartmentId { get; set; }
//         public string? ProfessionId { get; set; }
//         public bool? IsPrimary { get; set; } = true;
//         public bool? IsCurrent { get; set; } = true;
//         public DateTime? JobStartDate { get; set; }
//         public DateTime? JobEndDate { get; set; }
//         public byte IsActive { get; set; } = 1;
//         public byte IsDeleted { get; set; } = 0;
//         public string? CreatedBy { get; set; }
//         public DateTime? CreatedOn { get; set; } = DateTime.Now;
//         public string? CompanyCode { get; set; } = "COM-101";
//         public string? LocationCode { get; set; }="LOC-101";
//         public string? BranchCode { get; set; }="BRA-101";
//         public string? NodeCode { get; set; }="NOC-101";
//         public string? FinancialYearId { get; set; }="FY-101";
//         public string?SessionId { get; set; }
//         public readonly string ContactJobExperienceId = Guid.NewGuid().ToString();
//         internal class CreateContactJobExperienceCommandCommandHandler(ICrMDbContext applicationDbContext, IMapper mapper)
//             : IRequestHandler<CreateContactJobExperienceCommand, ApiResponse<string>>
//         {
//             public async Task<ApiResponse<string>> Handle(CreateContactJobExperienceCommand request, CancellationToken cancellationToken)
//             {
//                 var client = new MongoClient(applicationDbContext.ConnectionStrings);
//                 var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
//                 session.StartTransaction();
//                 try
//                 {
//                     var filterJobDetail = Builders<CrmContactJobExperienceEntity>.Filter
//                         .Eq(x => x.ContactPersonId, request.ContactPersonId);
//                     if (filterJobDetail != null)
//                     {
//                         var updateJobDetail = Builders<CrmContactJobExperienceEntity>.Update
//                             .Set(x => x.IsCurrent, false);
//                         await applicationDbContext.CrmContactJobExperience.UpdateOneAsync(session, filterJobDetail,
//                             updateJobDetail,
//                             cancellationToken: cancellationToken);
//                     }
//
//                     var contactDetail = applicationDbContext.CrmMstContactBook
//                         .AsQueryable().FirstOrDefault(x => x.ContactPersonId == request.ContactPersonId);
//                     var crmContactJobExperienceEntity = new CrmContactJobExperienceEntity
//                     {
//                         OrganizationId = request.OrganizationId,
//                         ContactPersonId = request.ContactPersonId,
//                         ContactBookId = contactDetail?.ContactBookId,
//                         LedgerId = contactDetail?.LedgerId,
//                         DesignationId = request.DesignationId,
//                         DepartmentId = request.DepartmentId,
//                         ProfessionId = request.ProfessionId,
//                         IsPrimary = request.IsPrimary,
//                         IsCurrent = request.IsCurrent,
//                         JobStartDate = request.JobStartDate,
//                         JobEndDate = request.JobEndDate,
//                         ContactJobExperienceId = request.ContactJobExperienceId
//                     };
//                     await applicationDbContext.CrmContactJobExperience.InsertOneAsync(session,
//                         crmContactJobExperienceEntity, cancellationToken: cancellationToken);
//                     await session.CommitTransactionAsync(cancellationToken);
//                     if (crmContactJobExperienceEntity.ContactJobExperienceId != null)
//                     {
//                         return new ApiResponse<string>(crmContactJobExperienceEntity.ContactJobExperienceId.ToString(),
//                             "SAVE","Job experience save success fully","SUCCESS");
//                     }
//                     else
//                     {
//                         await session.AbortTransactionAsync(cancellationToken);
//                         return new ApiResponse<string>(null,
//                             "Record No Save","Job experience save success fully","ERROR");
//                     }
//                 }
//                 catch (Exception ex)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return new ApiResponse<string>(null,
//                         "Record No Save","Job experience save success fully","ERROR");
//                 }
//
//             }
//         }
//     }
// }
