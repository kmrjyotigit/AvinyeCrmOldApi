using AvinyeCrm.Crm.Application.Shared.Extensions;
using AvinyeCrm.Crm.Application.Shared.Models;
using AvinyeCrm.Crm.Domain.Dto;
using AvinyeCrm.Support.Application.Shared.Interface;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportType.Queries.GetAll;

 public class GetAllSupportTypeQuery : IRequest<PaginatedList<CrmMstSupportTypeDto>>
    {
        public string? searchColoum { get; init; }
        public string? searchValue { get; init; }
        public string? sortColumn { get; init; }
        public string? sortOrder { get; init; }
        public string? fields { get; init; }
        private int pageNumber { get; init; } = 1;
        private int pageSize { get; init; } = 10;
        internal class GetAllSupportTypeQueryHandler(ICrMDbContext applicationDbContext)
            : IRequestHandler<GetAllSupportTypeQuery, PaginatedList<CrmMstSupportTypeDto>>
        {
            public async Task<PaginatedList<CrmMstSupportTypeDto>> Handle(GetAllSupportTypeQuery request, CancellationToken cancellationToken)
            {
               
                var crmMstSupportTypes= new List<CrmMstSupportTypeDto>();
                var supportCollections =  applicationDbContext.CrmMstSupportType.AsQueryable().Select(x=> new {x.supportTypeId,x.supportType,x,x.masterSupportTypeId,x.iSActive,x.iSDeleted}).Where(_=>true);
              
                foreach (var supportCollection in supportCollections)
                {
                    CrmMstSupportTypeDto obgCrmMst= new CrmMstSupportTypeDto();
                    obgCrmMst.supportTypeId = supportCollection.supportTypeId;
                    obgCrmMst.supportType = supportCollection.supportType;
                    obgCrmMst.iSActive = supportCollection.iSActive == 1 ? "Active" : "Deactive";
                    if (supportCollection.masterSupportTypeId?.ToString()!="0")
                    {
                        obgCrmMst.masterSupportType = applicationDbContext.CrmMstSupportType
                                                                                                   .Find(x => x.supportTypeId == supportCollection.masterSupportTypeId)
                                                                                                   .FirstOrDefault().supportType?.ToString();
                    }
                    crmMstSupportTypes.Add(obgCrmMst);
                }


                if (request.searchColoum != null)
                {
                    var searchParam = System. Text.Json.JsonSerializer.Deserialize<List<TableSearchColoum>>(request.searchColoum);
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
                var result =await crmMstSupportTypes.AsQueryable().Select(x => new CrmMstSupportTypeDto()
                {
                    supportType = x.supportType,

                    masterSupportTypeId = x.masterSupportTypeId,


                    masterSupportType = x.masterSupportType ?? "Primary",
iSActive = x.iSActive

                }).PaginatedListAsync(request.pageNumber, request.pageSize, 0, cancellationToken);
                return  result;
            }
        }
    }
