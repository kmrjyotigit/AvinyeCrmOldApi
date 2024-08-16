using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto;
using AvinyeCrm.Support.Domain.Entity.Master;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Master.Department.Queries.AutoComplete
{
    public class AutoCompleteDepartmentQuery : IRequest<List<CrmMstDepartmentAutoCompDto>>
    {
        public string? SearchParam { get; init; } = "";

        internal class AutoCompleteContactTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<AutoCompleteDepartmentQuery, List<CrmMstDepartmentAutoCompDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<List<CrmMstDepartmentAutoCompDto>> Handle(AutoCompleteDepartmentQuery request, CancellationToken cancellationToken)
            {
                var filterBuilder = Builders<CrmMstDepartmentEntity>.Filter;
                var filter = filterBuilder.Eq(x => x.IsDeleted, 0);

                if (!string.IsNullOrEmpty(request.SearchParam))
                {
                    filter &= filterBuilder.Regex(x => x.Department, new BsonRegularExpression(request.SearchParam, "i"));
                }

                var contactType = await applicationDbContext.CrmMstDepartment
                    .Find(filter)
                    .Limit(10)
                    .ToListAsync(cancellationToken);

                return contactType.Select(x => new CrmMstDepartmentAutoCompDto
                {
                    DepartmentId = x.DepartmentId,
                    Department = x.Department
                }).ToList();
            }
        }
    }
}
