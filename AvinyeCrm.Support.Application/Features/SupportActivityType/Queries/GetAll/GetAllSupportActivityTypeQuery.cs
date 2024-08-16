using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Wrappers;
using AvinyeCrm.Support.Domain.Dto.SupportActivity;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportActivityType.Queries.GetAll;
    public class AllSupportActivityTypeQuery : IRequest<ApiResponse<SupportActivityTypeDto>>
    {
        public string? CreatedBy { get; set; }
        public string?SessionId { get; set; }
        internal class
            AllSupportActivityTypeQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper, IMemoryCache cache)
            : IRequestHandler<AllSupportActivityTypeQuery,ApiResponse<SupportActivityTypeDto>>
        {
            private readonly IMapper _mapper = mapper;
            public async Task<ApiResponse<SupportActivityTypeDto>> Handle(AllSupportActivityTypeQuery request,
                CancellationToken cancellationToken)
            {
                try
                {
                    List<SupportActivityTypeDto> supportActivityType = applicationDbContext.CrmMstSupportActivityType.AsQueryable().Where(x=>x.SupportVisibilityStatus=="USER").Select(x =>
                        new SupportActivityTypeDto
                        {
                            SupportActivityType = x.SupportType,
                            SupportActivityTypeId = x.SupportTypeId,
                            PriorityPoint=0

                        }).ToList();
                    return new ApiResponse<SupportActivityTypeDto>(null,"SESSION",
                        "", "SUCCESS",supportActivityType);
                }
                catch (Exception e)
                {
                    return null;
                }

            }
        }
    }

