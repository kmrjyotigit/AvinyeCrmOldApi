using AvinyeCrm.Support.Application.Features.Utility.Queries.SupportActivity;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.SupportActivity.Queries.GetAll;

 public class AllSupportActivityQuery : IRequest<PaginatedList<CrmMstSupportActivityDto>>
    {
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        private int PageNumber { get; init; } = 1;
        private int PageSize { get; init; } = 10;
        internal class AllSupportActivityQueryHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<AllSupportActivityQuery, PaginatedList<CrmMstSupportActivityDto>>
        {
            public async Task<PaginatedList<CrmMstSupportActivityDto>> Handle(AllSupportActivityQuery request, CancellationToken cancellationToken)
            {
               
                var crmMstSupportActivity= new List<CrmMstSupportActivityDto>();
                var supportCollections =  applicationDbContext.CrmMstSupportActivity.AsQueryable().Select(x=> new {x.SupportActivityId,x.SupportActivity, x.SupportSysCode,x.SupportActivityType,x.MasterSupportActivityId,x.IsActive,x.IsDeleted,x.SupportPriority,}).Where(_=>true);

                CrmMstSupportActivityUtility crmMstSupportActivityUtility = new CrmMstSupportActivityUtility();
                foreach (var supportCollection in supportCollections)
                {
                    CrmMstSupportActivityDto obgCrmMst= new CrmMstSupportActivityDto();
                    obgCrmMst.SupportActivityId = supportCollection.SupportActivityId;
                    obgCrmMst.SupportActivity = supportCollection.SupportActivity;
                    obgCrmMst.SupportActivityType = supportCollection.SupportActivityType;
                    obgCrmMst.SupportPriority = supportCollection.SupportPriority;
                    obgCrmMst.IsActive = supportCollection.IsActive == 1 ? "Active" : "Deactive";
                    if (!string.IsNullOrEmpty(supportCollection.MasterSupportActivityId))
                    {
                        obgCrmMst.MasterSupportActivity =
                            crmMstSupportActivityUtility.GetSupportActivityAcordingMasterId(
                                supportCollection.MasterSupportActivityId, applicationDbContext);
                    }


                    crmMstSupportActivity.Add(obgCrmMst);
                }


                if (request.SearchColoum != null)
                {
                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColoum);
                    // if (searchParam != null)
                    //     foreach (var param in searchParam)
                    //     {
                    //         //string regexPattern = "^J.*";
                    //         if (param.matchColoum?.ToLower() == "Global".ToLower())
                    //         {
                    //             crmMstProfessions =
                    //             [
                    //                 ..crmMstProfessions.AsQueryable().Where(x =>
                    //                     x.masterProfession != null && param.matchValue != null && x.profession != null && (x.profession.Contains(param.matchValue) ||
                    //                         x.masterProfession.Contains(param.matchValue)))
                    //             ];
                    //         }
                    //         else if (param.matchColoum?.ToLower() == "profession".ToLower())
                    //         {
                    //             crmMstProfessions =
                    //             [
                    //                 ..crmMstProfessions.AsQueryable()
                    //                     .Where(x => param.matchValue != null && x.profession != null && Regex.IsMatch(x.profession,param.matchValue,RegexOptions.IgnoreCase))
                    //             ];
                    //         }
                    //         else if (param.matchColoum?.ToLower() == "masterProfession".ToLower())
                    //         {
                    //             crmMstProfessions =
                    //             [
                    //                 ..crmMstProfessions.AsQueryable().Where(x =>
                    //                     x.profession != null && param.matchValue != null && x.masterProfession != null &&
                    //                     x.profession.Contains(param.matchValue))
                    //             ];
                    //         }
                    //     }
                }
                var result =await crmMstSupportActivity.AsQueryable().Select(x => new CrmMstSupportActivityDto
                {
                    SupportActivity = x.SupportActivity,
                    SupportActivityId = x.SupportActivityId,
                    IsActive = x.IsActive,
                    MasterSupportActivity = x.MasterSupportActivity
                }).PaginatedListAsync(request.PageNumber, request.PageSize, 0, cancellationToken);
                return  result;
            }
        }
    }
