using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.SupportActivity;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Queries.GetSupportSolutionDetail;


    public class SupportTicketSolutionDetailQuery : IRequest<PaginatedList<CrmSupportTicketSolutionDto>>
    {
        public string? FilterReference { get; set; }
        public string? SearchColoum { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;

        internal class
            SupportTicketSolutionDetailQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
            : IRequestHandler<SupportTicketSolutionDetailQuery, PaginatedList<CrmSupportTicketSolutionDto>>
        {
            private readonly IMapper _mapper = mapper;

            public async Task<PaginatedList<CrmSupportTicketSolutionDto>> Handle(SupportTicketSolutionDetailQuery request,
                CancellationToken cancellationToken)
            {
                var crmMstTicketCollection = applicationDbContext.CrmSupportTicketSolution.AsQueryable().Select(x => new
                {
                    x.ContactId,x.KnowledgeBaseCategory, x.KnowledgeBase, x.SolutionProvide, x.TicketSolutionCreateBy,x.TicketSolutionCreateDate,x.TicketIssueId,x.ContactPersonOther
                }).Where(x=>x.TicketIssueId==request.FilterReference);
                var crmSupportTicketSolutions= new List<CrmSupportTicketSolutionDto>();
                foreach (var crmSupportTicketSolution in crmMstTicketCollection)
                {
                    CrmSupportTicketSolutionDto obgCrmTicketSolu= new CrmSupportTicketSolutionDto();
                    obgCrmTicketSolu.KnowledgeBase = crmSupportTicketSolution.KnowledgeBase;
                    obgCrmTicketSolu.KnowledgeBaseCategory = crmSupportTicketSolution.KnowledgeBaseCategory;
                    obgCrmTicketSolu.SolutionProvide = crmSupportTicketSolution.SolutionProvide;
                    obgCrmTicketSolu.TicketSolutionCreateBy = crmSupportTicketSolution.TicketSolutionCreateBy;
                    obgCrmTicketSolu.TicketSolutionCreateDate = crmSupportTicketSolution.TicketSolutionCreateDate;
                    if (string.IsNullOrEmpty(crmSupportTicketSolution.ContactPersonOther))
                    {
                        if (crmSupportTicketSolution.ContactId?.ToString() != "")
                        {
                            obgCrmTicketSolu.ContactPerson = applicationDbContext.CrmMstContact
                                .Find(x => x.ContactId == crmSupportTicketSolution.ContactId)
                                .FirstOrDefault().FirstName?.ToString();
                        }
                    }
                    else
                    {
                        obgCrmTicketSolu.ContactPerson = crmSupportTicketSolution.ContactPersonOther;
                    }

                    if (crmSupportTicketSolution.TicketSolutionCreateBy?.ToString()!="")
                    {
                        obgCrmTicketSolu.TicketSolutionCreateBy = applicationDbContext.MstSystemUser
                            .Find(x => x.UserId == crmSupportTicketSolution.TicketSolutionCreateBy)
                            .FirstOrDefault().FirstName?.ToString();
                    }
                    crmSupportTicketSolutions.Add(obgCrmTicketSolu);
                }

                var result = await crmSupportTicketSolutions.AsQueryable().Select(x => new CrmSupportTicketSolutionDto
                {
                   KnowledgeBase = x.KnowledgeBase,
                   KnowledgeBaseCategory = x.KnowledgeBaseCategory,
                   SolutionProvide = x.SolutionProvide,
                   TicketSolutionCreateBy = x.TicketSolutionCreateBy,
                   TicketSolutionCreateDate = x.TicketSolutionCreateDate,
                   ContactPerson = x.ContactPerson

                }).PaginatedListAsync(request.PageNumber, request.PageSize,0, cancellationToken);
                return result;

            }
        }
    }

