using AvinyeCrm.Crm.Application.Shared.Extensions;
using AvinyeCrm.Crm.Application.Shared.Models;
using AvinyeCrm.Crm.Domain.Dto;
using AvinyeCrm.Support.Application.Shared.Interface;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportGroup.Queries.GetAll;

 public class GetAllSupportGroupQuery : IRequest<PaginatedList<CrmMstSupportGroupDto>>
    {
        public string? searchColoum { get; init; }
        public string? searchValue { get; init; }
        public string? sortColumn { get; init; }
        public string? sortOrder { get; init; }
        public string? fields { get; init; }
        private int pageNumber { get; init; } = 1;
        private int pageSize { get; init; } = 10;
        internal class GetAllSupportActivityQueryHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<GetAllSupportGroupQuery, PaginatedList<CrmMstSupportGroupDto>>
        {
            public async Task<PaginatedList<CrmMstSupportGroupDto>> Handle(GetAllSupportGroupQuery request, CancellationToken cancellationToken)
            {
               
                var crmMstSupportGroups= new List<CrmMstSupportGroupDto>();
                var supportCollections =  applicationDbContext.CrmMstSupportGroup.AsQueryable().Select(x=> new {x.supportGroupId,x.supportGroup,x,x.masterSupportGroupId,x.iSActive,x.iSDeleted}).Where(_=>true);
              
                foreach (var supportCollection in supportCollections)
                {
                    CrmMstSupportGroupDto obgCrmMst= new CrmMstSupportGroupDto();
                    obgCrmMst.supportGroupId = supportCollection.supportGroupId;
                    obgCrmMst.supportGroup = supportCollection.supportGroup;
                    obgCrmMst.iSActive = supportCollection.iSActive == 1 ? "Active" : "Deactive";
                    if (supportCollection.masterSupportGroupId?.ToString()!="0")
                    {
                        obgCrmMst.masterSupportGroup = applicationDbContext.CrmMstSupportGroup
                                                                                                   .Find(x => x.supportGroupId == supportCollection.masterSupportGroupId)
                                                                                                   .FirstOrDefault().supportGroup?.ToString();
                    }
                    crmMstSupportGroups.Add(obgCrmMst);
                }


                if (request.searchColoum != null)
                {
                    var searchParam = System.Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.searchColoum);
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
                var result =await crmMstSupportGroups.AsQueryable().Select(x => new CrmMstSupportGroupDto()
                {
                    supportGroup = x.supportGroup,

                    supportGroupId = x.supportGroupId,


                    masterSupportGroup = x.masterSupportGroup ?? "Primary",
iSActive = x.iSActive

                }).PaginatedListAsync(request.pageNumber, request.pageSize, 0, cancellationToken);
                return  result;
            }
        }
    }
