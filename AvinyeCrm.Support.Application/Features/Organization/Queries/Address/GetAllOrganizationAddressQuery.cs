using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.Contact;
using AvinyeCrm.Support.Domain.Dto.Organization;
using AvinyeCrm.Support.Domain.Entity.SystemSettings;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Organization.Queries.Address
{
    public class AllOrganizationAddressQuery : IRequest<PaginatedList<CrmOrganizationAddressDetailDto>>
    {
        public string? FilterReference { get; set; }
        public string? SearchColumn { get; init; }
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortOrder { get; init; }
        public string? Fields { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }

    internal class AllOrganizationAddressQueryHandler(
        ICrMDbContext applicationDbContext,
        IMapper mapper,
        ICacheService cacheService)
        : IRequestHandler<AllOrganizationAddressQuery, PaginatedList<CrmOrganizationAddressDetailDto>>
    {
        private readonly IMapper _mapper = mapper;
        private readonly ICacheService _cacheService = cacheService;

        public async Task<PaginatedList<CrmOrganizationAddressDetailDto>> Handle(AllOrganizationAddressQuery request, CancellationToken cancellationToken)
        {
            var contact = await FetchDataFromDb(request, cancellationToken);
            return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
        }

        private async Task<List<CrmOrganizationAddressDetailDto>> FetchDataFromDb(AllOrganizationAddressQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var orgAddresses = await applicationDbContext.CrmAddressDetail
                    .Find(x => x.OrganizationId == request.SearchValue)
                    .ToListAsync(cancellationToken);

                var addressTypes = await applicationDbContext.CrmSystemAddressType
                    .Find(Builders<CrmSystemAddressType>.Filter.Empty)
                    .ToListAsync(cancellationToken);

                var visitTimeSlots = await applicationDbContext.CrmSystemVisitTimeSlot
                    .Find(Builders<CrmSystemVisitTimeSlot>.Filter.Empty)
                    .ToListAsync(cancellationToken);
                var query = from orgAddress in orgAddresses
                    join addressType in addressTypes on orgAddress.AddressTypeId equals addressType.AddressTypeId into addressTypeGroup
                    from addressTypeG in addressTypeGroup.DefaultIfEmpty()
                    join visitTimeSlot in visitTimeSlots on orgAddress.VisitTimeSlotId equals visitTimeSlot.VisitTimeSlotId into visitTimeSlotGroup
                    from visitTimeSlotG in visitTimeSlotGroup.DefaultIfEmpty()
                    select new CrmOrganizationAddressDetailDto
                    {
                        AddressType = addressTypeG?.AddressType ?? "No organization found",
                        VisitTimeSlot = visitTimeSlotG?.VisitTimeSlot ?? "No designation found",
                        PinCode = orgAddress.PinCode,
                        Location = orgAddress.Location,
                        NearestLandMark = orgAddress.NearestLandMark,
                        Address = orgAddress.Address,
                        //IsActive = jobExperience.IsActive == 1 ? "Active" : "Deactive"
                    };

                var contactBooks = query.ToList();
                return contactBooks;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        private async Task<PaginatedList<CrmOrganizationAddressDetailDto>> PaginateData(List<CrmOrganizationAddressDetailDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var paginatedList = await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, contactBooks.Count, cancellationToken);
            return paginatedList;
        }
    }
}
