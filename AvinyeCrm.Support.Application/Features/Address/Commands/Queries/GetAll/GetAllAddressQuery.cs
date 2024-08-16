using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Extensions;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Application.Shared.Models;
using AvinyeCrm.Support.Domain.Dto;
using MediatR;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Address.Commands.Queries.GetAll;

public class AllAddressQuery : IRequest<PaginatedList<AddressDto>>
{
    // public string? SearchColoum { get; init; }
    // public string? SearchValue { get; init; }
    // public string? SortColumn { get; init; }
    // public string? SortOrder { get; init; }
    // public string? Fields { get; init; }
    // private int PageNumber { get; init; } = 1;
    // private int PageSize { get; init; } = 10;
    // internal class GetAllAddressQueryHandler(ICrMDbContext applicationDbContext, IMapper mapper)
    //     : IRequestHandler<GetAllAddressQuery, PaginatedList<AddressDto>>
    // {
    //     private readonly IMapper _mapper = mapper;
    //     public async Task<PaginatedList<AddressDto>> Handle(GetAllAddressQuery request, CancellationToken cancellationToken)
    //     {
    //         var crmMstContactCollection = applicationDbContext.CrmAddressDetail.AsQueryable().Select(x => new
    //         {
    //             x.ReferenceId,x.AddressId,x.AddressTypeCode, x.AddressType, x.Address, x.PinCode, x.Location,x.NearestLandMark,
    //             x.VisitTimeSlot, x.VisitTimeSlotCode, x.IsActive,x.IsPrimaryAddress,x.Latitude,x.Longitude
    //         }).Where(x=>x.ReferenceId==request.SearchValue);
    //         var result = await crmMstContactCollection.Select(x => new AddressDto
    //         {
    //             AddressId = x.AddressId,
    //             AddressTypeCode = x.AddressTypeCode,
    //             AddressType = x.AddressType,
    //             Address = x.Address,
    //             PinCode = x.PinCode ,
    //             Location = x.Location ?? "Primary",
    //             NearestLandMark = x.NearestLandMark,
    //             VisitTimeSlot=x.VisitTimeSlot,
    //             VisitTimeSlotCode = x.VisitTimeSlotCode,
    //             Latitude = x.Latitude,
    //             Longitude=x.Longitude
    //         }).PaginatedListAsync(1, 100,0, cancellationToken);
    //         return result;
    //     }
    // }
}
