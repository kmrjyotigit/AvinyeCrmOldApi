

using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.Master;


    public class CrmMstContactEntity:BaseEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("contact_id")] public  string?  ContactId { get; set; }
        [BsonElement("record_number")] public  Int32?  RecordNumber { get; set; }
        [BsonElement("offline_id")] public  string?  OfflineId { get; set; }
        [BsonElement("contact_code")] public  string?  ContactCode { get; set; }
        [BsonElement("contact_title")] public  string?  ContactTitle { get; set; }
        [BsonElement("contact_first_name")] public  string?  ContactFirstName { get; set; }
        [BsonElement("contact_middle_name")] public  string?  ContactMiddleName { get; set; }
        [BsonElement("contact_last_name")] public  string?  ContactLastName { get; set; }
        [BsonElement("contact_date_of_birth")] public  string?  ContactDateOfBirth { get; set; }
        [BsonElement("contact_date_of_anniversary")] public  string?  ContactDateOfAnniversary { get; set; }
        [BsonElement("organization_id")] public  string?  OrganizationId { get; set; }
        [BsonElement("business_type_id")] public  string?  BusinessTypeId { get; set; }
        [BsonElement("business_trade_id")] public  string?  BusinessTradeId { get; set; }
        [BsonElement("contact_group_id")] public  string?  ContactGroupId { get; set; }
        [BsonElement("contact_type_id")] public  string?  ContactTypeId { get; set; }
        [BsonElement("contact_status")] public  string?  ContactStatus { get; set; }
        [BsonElement("ledger_id")] public  string?  LedgerId { get; set; }
        [BsonElement("ledger")] public  string?  Ledger { get; set; }
        [BsonElement("organization_logId")] public  string?  OrganizationLogId { get; set; }
        [BsonElement("organization")] public  string?  Organization { get; set; }
        [BsonElement("department_id")] public  string?  DepartmentId { get; set; }
        [BsonElement("designation_id")] public  string?  DesignationId { get; set; }
        [BsonElement("profession_id")] public  string?  ProfessionId { get; set; }
        [BsonElement("count_code")] public  string?  CountCode { get; set; }
        [BsonElement("primary_mobile_no")] public  string?  PrimaryMobileNo { get; set; }
        [BsonElement("primary_whatsapp_no")] public  string?  PrimaryWhatsappNo { get; set; }
        [BsonElement("primary_email_id")] public  string?  PrimaryEmailId { get; set; }
        [BsonElement("location")] public  string?  Location { get; set; }
        [BsonElement("pin_code")] public  string?  PinCode { get; set; }
        [BsonElement("is_incomplete_data")] public  string?  IsIncompleteData { get; set; }
    }

