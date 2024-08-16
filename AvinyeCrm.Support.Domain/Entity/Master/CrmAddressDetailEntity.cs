using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;

public class CrmAddressDetailEntity:BaseEntity
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("address_id")] public  string?  AddressId { get; set; }
    [BsonElement("contact_book_id")] public  string?  ContactBookId { get; init; }
    [BsonElement("contact_person_id")] public  string?  ContactPersonId { get; init; }
    [BsonElement("organization_id")] public  string?  OrganizationId { get; init; }
    [BsonElement("ledger_id")] public  string?  LedgerId { get; set; }
    [BsonElement("contact_row_id")] public  string?  ContactRowId { get; set; }
    [BsonElement("company_row_id")] public  string?  CompanyRowId { get; set; }
    [BsonElement("address_type_id")] public  string?  AddressTypeId { get; set; }
    [BsonElement("address")] public  string?  Address { get; set; }
    [BsonElement("pin_code")] public  string?  PinCode { get; set; }
    [BsonElement("location")] public  string?  Location { get; set; }
    [BsonElement("nearest_land_mark")] public  string?  NearestLandMark { get; set; }
    [BsonElement("visit_time_slot_Id")] public  string?  VisitTimeSlotId { get; set; }
    [BsonElement("is_primary_address")] public  string?  IsPrimaryAddress { get; set; }
    [BsonElement("latitude")] public  string?  Latitude { get; set; }
    [BsonElement("longitude")] public  string?  Longitude { get; set; }
    [BsonElement("holiday_name")] public  string?  HolidayName { get; set; }
}
