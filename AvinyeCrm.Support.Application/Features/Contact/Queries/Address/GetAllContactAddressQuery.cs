using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto.Contact;
using AvinyeCrm.Support.Domain.Entity.Contact;
using AvinyeCrm.Support.Domain.Entity.Master;
using AvinyeCrm.Support.Domain.Entity.SystemSettings;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Contact.Queries.Address
{
    public class AllContactAddressQuery : IRequest<PaginatedList<CrmContactAddressDetailDto>>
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

    internal class AllContactBookQueryHandler(
        ICrMDbContext applicationDbContext,
        IMapper mapper,
        ICacheService cacheService)
        : IRequestHandler<AllContactAddressQuery, PaginatedList<CrmContactAddressDetailDto>>
    {
        private readonly IMapper _mapper = mapper;
        private readonly ICacheService _cacheService = cacheService;

        public async Task<PaginatedList<CrmContactAddressDetailDto>> Handle(AllContactAddressQuery request, CancellationToken cancellationToken)
        {
            var contact = await FetchDataFromDb(request, cancellationToken);
            return await PaginateData(contact, request.PageNumber, request.PageSize, cancellationToken);
        }

        private async Task<List<CrmContactAddressDetailDto>> FetchDataFromDb(AllContactAddressQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var contactAddresses = await applicationDbContext.CrmAddressDetail
                    .Find(x => x.ContactPersonId == request.SearchValue)
                    .ToListAsync(cancellationToken);

                var addressTypes = await applicationDbContext.CrmSystemAddressType
                    .Find(Builders<CrmSystemAddressType>.Filter.Empty)
                    .ToListAsync(cancellationToken);

                var visitTimeSlots = await applicationDbContext.CrmSystemVisitTimeSlot
                    .Find(Builders<CrmSystemVisitTimeSlot>.Filter.Empty)
                    .ToListAsync(cancellationToken);
                var query = from contactAddress in contactAddresses
                    join addressType in addressTypes on contactAddress.AddressTypeId equals addressType.AddressTypeId into addressTypeGroup
                    from addressTypeG in addressTypeGroup.DefaultIfEmpty()
                    join visitTimeSlot in visitTimeSlots on contactAddress.VisitTimeSlotId equals visitTimeSlot.VisitTimeSlotId into visitTimeSlotGroup
                    from visitTimeSlotG in visitTimeSlotGroup.DefaultIfEmpty()
                    select new CrmContactAddressDetailDto
                    {
                        AddressType = addressTypeG?.AddressType ?? "No organization found",
                        VisitTimeSlot = visitTimeSlotG?.VisitTimeSlot ?? "No designation found",
                        PinCode = contactAddress.PinCode,
                        Location = contactAddress.Location,
                        NearestLandMark = contactAddress.NearestLandMark,
                        Address = contactAddress.Address,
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

        private async Task<PaginatedList<CrmContactAddressDetailDto>> PaginateData(List<CrmContactAddressDetailDto> contactBooks, int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var paginatedList = await contactBooks.AsQueryable().PaginatedListAsync(pageNumber, pageSize, contactBooks.Count, cancellationToken);
            return paginatedList;
        }
    }
}
