using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Contact;
public class CrmMstOrganizationEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("organization_id")] public  string?  OrganizationId { get; set; }
    [BsonElement("record_number")] public  Int32?  RecordNumber { get; set; }
    [BsonElement("offline_id")] public  string?  OfflineId { get; set; }
    [BsonElement("organization_code")] public  string?  OrganizationCode { get; set; }
    [BsonElement("organization_name")] public  string?  OrganizationName { get; set; }
    [BsonElement("master_organization_id")] public  string?  MasterOrganizationId { get; set; }
    [BsonElement("no_off_child_company")] public  int?  NoOffChildCompany { get; set; }
    [BsonElement("no_off_contact")] public  int?  MoOffContact { get; set; }
    [BsonElement("organization_branch_code")] public  string?  OrganizationBranchCode { get; set; }
    [BsonElement("organization_type_id")] public  string?  OrganizationTypeId { get; set; }
    [BsonElement("organization_group_id")] public  string?  OrganizationGroupId { get; set; }
    [BsonElement("business_trade_id")] public  string?  BusinessTradeId { get; set; }
    [BsonElement("business_type_id")] public  string?  BusinessTypeId { get; set; }
    [BsonElement("owner_name")] public  string?  OwnerName { get; set; }
    [BsonElement("primary_mobile_no")] public  string?  PrimaryMobileNo { get; set; }
    [BsonElement("count_code")] public  string?  CountCode { get; set; }
    [BsonElement("primary_phone_no")] public  string?  PrimaryPhoneNo { get; set; }
    [BsonElement("primary_whatsapp_no")] public  string?  PrimaryWhatsappNo { get; set; }
    [BsonElement("primary_email_id")] public  string?  PrimaryEmailId { get; set; }
    [BsonElement("primary_website")] public  string?  PrimaryWebsite { get; set; }
    [BsonElement("primary_skype_id")] public  string?  PrimarySkypeId { get; set; }
    [BsonElement("organization_system_code")] public  string?  OrganizationSystemCode { get; set; }
    [BsonElement("location")] public  string?  Location { get; set; }
    [BsonElement("pinCode")] public  string?  PinCode { get; set; }
    [BsonElement("organizationLicenceNo")] public  string?  OrganizationLicenceNo { get; set; }
    [BsonElement("is_incomplete_data")] public  string?  IsIncompleteData { get; set; }
}
