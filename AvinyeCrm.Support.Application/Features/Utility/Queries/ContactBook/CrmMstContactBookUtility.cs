using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.model;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.Queries.ContactBook;

public class CrmMstContactBookUtility
{
    public List<ContactBookDetail>? GetContactBookDetail(string? contactBookId,ICrMDbContext applicationDbContext)
    {
        List<ContactBookDetail>? contactBookDetail = new List<ContactBookDetail>();
        contactBookDetail = applicationDbContext.CrmMstContactBook.AsQueryable()
            .Where(x => x.ContactBookId == contactBookId).Select(x => new ContactBookDetail
            {
              ContactPerson  = x.ContactPersonName,
              OrganizationName = x.OrganizationName
            }).ToList();
        if (!contactBookDetail.Any())
        {
            ContactBookDetail obg = new ContactBookDetail();
            obg.OrganizationName = "";
            obg.ContactPerson = "";
            contactBookDetail.Add(obg);
        }

        return contactBookDetail;
    }




}
