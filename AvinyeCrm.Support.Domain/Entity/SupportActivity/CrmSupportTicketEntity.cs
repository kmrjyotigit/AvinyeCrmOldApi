using AvinyeCrm.Support.Domain.Entity.Common;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AvinyeCrm.Support.Domain.Entity.SupportActivity
{

    public class CrmSupportTicketEntity:BaseEntity
    {
         [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("ticket_id")] public required string TicketId { get; set; }
        [BsonElement("offline_Id")] public string? OfflineId { get; set; }
        [BsonElement("ticket_code")] public  string? TicketCode { get; set; }
        [BsonElement("ticket_sys_code")] public  string? TicketSysCode { get; set; }
        [BsonElement("user_ticket_code")] public string? UserTicketCode { get; set; }
        [BsonElement("contact_book_id")] public required  string ContactBookId { get; set; }
        [BsonElement("contact_no")] public required string?  ContactNo { get; set; }
        [BsonElement("contact_person_id")] public  string?  ContactPersonId { get; set; }
        [BsonElement("contact_person_name")] public  string?  ContactPersonName { get; set; }
        [BsonElement("organization_id")] public  string?  OrganizationId { get; set; }
        [BsonElement("organization_name")] public  string?  OrganizationName { get; set; }
        [BsonElement("ticket_create_by_id")] public required string? TicketCreateById { get; set; }
        [BsonElement("ticket_create_date")] public required DateTime TicketCreateDate { get; set; }
        [BsonElement("ticket_closed_by_id")] public string? TicketClosedById { get; set; }
        [BsonElement("ticket_closed_date")] public DateTime? TicketClosedDate { get; set; } = null;
        [BsonElement("ticket_closed_remarks")] public string? TicketClosedRemarks { get; set; }
        [BsonElement("ticket_first_response_time")] public DateTime? TicketFirstResponseTime { get; set; } = null;
        [BsonElement("service_level_agreement")] public DateTime? ServiceLevelAgreement { get; set; } = null;
        [BsonElement("ticket_around_time")] public DateTime? TicketAroundTime { get; set; } = null;
        [BsonElement("number_off_call")] public int? NumberOffCall { get; set; } = 0;
        [BsonElement("call_after_activity")] public int? CallAfterActivity { get; set; } = 0;
        [BsonElement("no_off_message")] public int? NoOffMessage { get; set; } = 0;
        [BsonElement("message_after_activity")] public int? MessageAfterActivity { get; set; } = 0;
        [BsonElement("no_off_email")] public int? NoOffEmail { get; set; } = 0;
        [BsonElement("no_off_email_after_activity")] public int? NoOffEmailAfterActivity { get; set; } = 0;
        [BsonElement("no_off_visit")] public int? NoOffVisit { get; set; } = 0;
        [BsonElement("visit_pending")] public int? VisitPending { get; set; } = 0;
        [BsonElement("problem_count")] public int ProblemCount { get; set; } = 0;
        [BsonElement("ticket_status")] public int? TicketStatus { get; set; } = 1;
        [BsonElement("last_activity_reference_type_id")] public  string? LastActivityReferenceTypeId { get; set; }
        [BsonElement("last_activity_reference_id")] public  string? LastActivityReferenceId { get; set; }
        [BsonElement("last_activity_status_id")] public string? LastActivityStatusId { get; set; }
        [BsonElement("last_activity_type_id")] public string? LastActivityTypeId { get; set; }
        [BsonElement("last_activity_system_status_id")] public string? LastActivitySystemStatusId { get; set; }
        [BsonElement("last_activity_system_type_id")] public string? LastActivitySystemTypeId { get; set; }
        [BsonElement("last_activity_datetime")] public  DateTime? LastActivityDateTime { get; set; }
        [BsonElement("last_activity_by_id")] public string? LastActivityById { get; set; }
        [BsonElement("last_activity_session_id")] public string? LastActivitySessionId { get; set; }
        [BsonElement("ticket_current_working_status")] public string? TicketCurrentWorkingStatus { get; set; }
        [BsonElement("ticket_current_working_by")] public string? TicketCurrentWorkingBy { get; set; }
        [BsonElement("ticket_current_working_datetime_start")] public DateTime? TicketCurrentWorkingDateTimeStart { get; set; }
        [BsonElement("ticket_current_working_datetime_end")] public DateTime? TicketCurrentWorkingDateTimeEnd { get; set; }
        [BsonElement("support_duration")] public int SupportDuration { get; set; }
        [BsonElement("executive_call_not_connected")] public int? ExecutiveCallNotConnected { get; set; } = 0;
        [BsonElement("executive_message_reminder_send")] public int? ExecutiveMessageReminderSend { get; set; } = 0;
        [BsonElement("executive_call_nack")] public int? ExecutiveCallBack { get; set; } = 0;
        [BsonElement("call_received")] public int? CallReceived { get; set; } = 0;
        [BsonElement("message_received")] public int? MessageReceived { get; set; } = 0;
        [BsonElement("ticket_create_source")] public required string TicketCreateSource { get; set; }
        [BsonElement("ticket_owner")] public required string? TicketOwner { get; set; }
        [BsonElement("ticket_transfer_reference_id")] public required string? TicketTransferReferenceId { get; set; }
        [BsonElement("ticket_transfer_reason")] public  string? TicketTransferReason { get; set; }
        [BsonElement("ticket_transfer_system_code")] public  string? TicketTransferSystemCode { get; set; }
        [BsonElement("ticket_transfer_datetime")] public DateTime? TicketTransferDatetime { get; set; }
        [BsonElement("whatsAppMessage")] public string? WhatsAppMessage { get; set; }
        [BsonElement("indexDateTime")] public DateTime? IndexDateTime { get; set; }
    }
}
