

using System.Text.Json.Serialization;
using MongoDB.Bson;

namespace AvinyeCrm.Support.Domain.Dto.SupportActivity;

public class CrmSupportTicketDetailDtos
{
    [JsonPropertyName("ticketId")] public string? TicketId { get; set; }
    [JsonPropertyName("userTicketCode")] public string? UserTicketCode { get; set; }
    [JsonPropertyName("ticketLastActivityType")]
    public string? TicketLastActivityType { get; set; }
    [JsonPropertyName("ticketLastActivityBy")]
    public string? TicketLastActivityBy { get; set; }
    [JsonPropertyName("contactNo")]
    public string? ContactNo { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("contactPersonName")]
    public string? ContactPersonName { get; set; }
    [JsonPropertyName("whatsAppMessage")]
    public string? WhatsAppMessage { get; set; }
    // [JsonPropertyName("organizationId")]
    // public string? OrganizationId { get; set; }
    // [JsonPropertyName("contactBookId")]
    // public string? ContactBookId { get; set; }
}

public class CrmSupportTicketDetailDto
{
    [JsonPropertyName("ticketId")]
    public string? TicketId { get; set; }
    [JsonPropertyName("userTicketCode")]
     public string? UserTicketCode { get; set; }
    [JsonPropertyName("ticketLastActivityType")]
    public string? TicketLastActivityType { get; set; }
    [JsonPropertyName("ticketLastActivityBy")]
    public string? TicketLastActivityBy { get; set; }
    [JsonPropertyName("contactNo")]
    public string? ContactNo { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("contactPersonName")]
    public string? ContactPersonName { get; set; }
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; set; }
    [JsonPropertyName("contactBookId")]
    public string? ContactBookId { get; set; }
    [JsonPropertyName("contactPersonId")]
    public string? ContactPersonId { get; set; }
    [JsonPropertyName("ticketLastActivityReference")]
    public string? TicketLastActivityReference { get; set; }
    [JsonPropertyName("ticketLastActivityStatus")]
    public string? TicketLastActivityStatus { get; set; }
    [JsonPropertyName("ticketCreateDate")]
    public DateTime? TicketCreateDate { get; set; }
    [JsonPropertyName("ticketLastActivityDate")]
    public DateTime? TicketLastActivityDate { get; set; }
    [JsonPropertyName("problemCount")]
    public string? ProblemCount { get; set; }
    [JsonPropertyName("ticketCurrentWorkingStatus")]
    public string? TicketCurrentWorkingStatus { get; set; }

    [JsonPropertyName("whatsAppMessage")] public string? WhatsAppMessage { get; set; } = "";

}

public class CrmSupportTicketHeaderDetailDto
{
    [JsonPropertyName("ticketNo")]
    public string? TicketNo { get; set; }
    [JsonPropertyName("ticketCreateDate")]
    public DateTime? TicketCreateDate { get; set; }
    [JsonPropertyName("ticketLastActivityDate")]
    public DateTime? TicketLastActivityDate { get; set; }
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("contactBookId")]
    public string? ContactBookId { get; set; }
    [JsonPropertyName("contactPersonId")]
    public string?ContactPersonId { get; set; }
    [JsonPropertyName("contactPersonName")]
    public string?ContactPersonName { get; set; }
    [JsonPropertyName("ticketLastActivityType")]
    public string? TicketLastActivityType { get; set; }
    [JsonPropertyName("ticketLastActivityBy")]
    public string? TicketLastActivityBy { get; set; }
    [JsonPropertyName("ticketFirstResponseTime")]
    public DateTime? TicketFirstResponseTime { get; set; }
    [JsonPropertyName("contactNo")]
    public string? ContactNo { get; set; }
    [JsonPropertyName("ticketLastActivityStatus")]
    public string?TicketLastActivityStatus { get; set; }
    [JsonPropertyName("ticketSysCode")]
    public string?TicketSysCode { get; set; }
    [JsonPropertyName("ticketAroundTime")]
    public DateTime?TicketAroundTime { get; set; }
    [JsonPropertyName("ticketId")]
    public string?TicketId { get; set; }
    [JsonPropertyName("problemCount")]
    public int? ProblemCount { get; set; }
    [JsonPropertyName("currentTicketSessionId")]
    public string? CurrentTicketSessionId { get; set; }
    [JsonPropertyName("ticketTransferTo")]
    public string? TicketTransferTo { get; set; }
    [JsonPropertyName("ticketTransferBy")]
    public string? TicketTransferBy { get; set; }
    [JsonPropertyName("ticketPriorityStatus")]
    public string? TicketPriorityStatus { get; set; }
    [JsonPropertyName("ticketTransferRemarks")]
    public string? TicketTransferRemarks { get; set; }
    [JsonPropertyName("ticketTransferDatetime")]
    public DateTime? TicketTransferDatetime { get; set; }
    [JsonPropertyName("ticketTicketStatusSystemCode")]
    public string? TicketTicketStatusSystemCode { get; set; }
    [JsonPropertyName("workLogUniqId")]
    public string? WorkLogUniqId { get; set; }
    [JsonPropertyName("serviceStopStatus")]
    public bool? ServiceStopStatus { get; set; }
    [JsonPropertyName("serviceStopReason")]
    public string? ServiceStopReason { get; set; }
}

public class CrmSupportTicketDetailAccordingContactDto
{
    [JsonPropertyName("ticketNo")]
    public string? TicketNo { get; set; }
    [JsonPropertyName("ticketId")]
    public string? TicketId { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("contactPersonName")]
    public string?ContactPersonName { get; set; }
    [JsonPropertyName("ticketLastActivityType")]
    public string? TicketLastActivityType { get; set; }
    [JsonPropertyName("ticketLastActivityBy")]
    public string? TicketLastActivityBy { get; set; }
    [JsonPropertyName("ticketLastActivityDate")]
    public DateTime? TicketLastActivityDate { get; set; }
    [JsonPropertyName("ticketCurrentStatus")]
    public string?TicketCurrentStatus { get; set; }
}

public class CrmSupportTicketOrganizationProfileDetail
{
    [JsonPropertyName("organizationName")] public string? OrganizationName { get; set; }
    [JsonPropertyName("ownerName")] public string? OwnerName { get; set; }
    [JsonPropertyName("primaryMobileNo")] public string? PrimaryMobileNo { get; set; }
    [JsonPropertyName("primaryEmailId")] public string? PrimaryEmailId { get; set; }
    [JsonPropertyName("location")] public string? Location { get; set; }
    [JsonPropertyName("pinCode")] public string? PinCode { get; set; }
}
public  class CrmSupportTicketContactProfileDetail
{
    [JsonPropertyName("firstName")] public string? FirstName { get; set; }
    [JsonPropertyName("profession")] public string? Profession { get; set; }
    [JsonPropertyName("designation")] public string? Designation { get; set; }
    [JsonPropertyName("department")] public string? Department { get; set; }
    [JsonPropertyName("primaryMobileNo")] public string? PrimaryMobileNo { get; set; }
    [JsonPropertyName("primaryEmailId")] public string? PrimaryEmailId { get; set; }
}

public  class CrmSupportTicketProductProfileDetail
{
    [JsonPropertyName("productName")] public string? ProductName { get; set; }
    [JsonPropertyName("businessTrade")] public string? BusinessTrade { get; set; }
    [JsonPropertyName("businessType")] public string? BusinessType { get; set; }
    [JsonPropertyName("noOffUser")] public string? NoOffUser { get; set; }
    [JsonPropertyName("licenceNo")] public string? LicenceNo { get; set; }
    [JsonPropertyName("renewalDate")] public string? RenewalDate { get; set; }
}

public class CrmSupportTicketCountStaticsDetail
{
    [JsonPropertyName("totalSpendTime")] public string? TotalSpendTime { get; set; } = "0";
    [JsonPropertyName("callReceived")] public int? CallReceived { get; set; } = 0;
    [JsonPropertyName("messageReceived")] public int? MessageReceived { get; set; } = 0;
    [JsonPropertyName("executiveCallNotPick")] public int? ExecutiveCallNotPick { get; set; } = 0;
    [JsonPropertyName("executiveCallBack")] public int? ExecutiveCallBack { get; set; } = 0;
    [JsonPropertyName("executiveMessageReminderSend")] public int? ExecutiveMessageReminderSend { get; set; } = 0;
}

public class CrmSupportTicketProfileDetailDto
{
  public CrmSupportTicketOrganizationProfileDetail? CrmSupportTicketOrganizationProfileDetail { get; set; }
  public CrmSupportTicketContactProfileDetail? CrmSupportTicketContactProfileDetail { get; set; }
  public CrmSupportTicketProductProfileDetail? CrmSupportTicketProductProfileDetail { get; set; }
  public CrmSupportTicketCountStaticsDetail? CrmSupportTicketCountStaticsDetail { get; set; }
}

public class CrmMySupportTicketDetailDto
{
    [JsonPropertyName("ticketId")]
    public string? TicketId { get; set; }
    [JsonPropertyName("userTicketCode")]
    public string? UserTicketCode { get; set; }
    [JsonPropertyName("ticketLastActivityType")]
    public string? TicketLastActivityType { get; set; }
    [JsonPropertyName("contactNo")]
    public string? ContactNo { get; set; }
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }
    [JsonPropertyName("contactPersonName")]
    public string? ContactPersonName { get; set; }
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; set; }
    [JsonPropertyName("contactBookId")]
    public string? ContactBookId { get; set; }
    [JsonPropertyName("contactPersonId")]
    public string? ContactPersonId { get; set; }
    [JsonPropertyName("ticketLastActivityStatus")]
    public string? TicketLastActivityStatus { get; set; }
    [JsonPropertyName("ticketCreateDate")]
    public DateTime? TicketCreateDate { get; set; }
    [JsonPropertyName("ticketLastActivityDate")]
    public DateTime? TicketLastActivityDate { get; set; }
    [JsonPropertyName("ticketTransferRemarks")]
    public string? TicketTransferRemarks { get; set; }
    [JsonPropertyName("ticketPriorityStatus")]
    public string? TicketPriorityStatus { get; set; }
    [JsonPropertyName("ticketTransferDatetime")]
    public DateTime? TicketTransferDatetime { get; set; }
    [JsonPropertyName("ticketTransferBy")]
    public string? TicketTransferBy { get; set; }


}

//
// [JsonPropertyName("ticketId")]
// public string? TicketId { get; set; }
// [JsonPropertyName("userTicketCode")]
// public string? UserTicketCode { get; set; }
// [JsonPropertyName("ticketLastActivityType")]
// public string? TicketLastActivityType { get; set; }
// [JsonPropertyName("contactNo")]
// public string? ContactNo { get; set; }
// [JsonPropertyName("organizationName")]
// public string? OrganizationName { get; set; }
// [JsonPropertyName("contactPersonName")]
// public string? ContactPersonName { get; set; }
// [JsonPropertyName("organizationId")]
// public string? OrganizationId { get; set; }
// [JsonPropertyName("contactBookId")]
// public string? ContactBookId { get; set; }
// [JsonPropertyName("contactPersonId")]
// public string? ContactPersonId { get; set; }
// [JsonPropertyName("ticketLastActivityStatus")]
// public string? TicketLastActivityStatus { get; set; }
// [JsonPropertyName("ticketCreateDate")]
// public DateTime? TicketCreateDate { get; set; }
// [JsonPropertyName("ticketLastActivityDate")]
// public DateTime? TicketLastActivityDate { get; set; }
// [JsonPropertyName("ticketTransferRemarks")]
// public string? TicketTransferRemarks { get; set; }
// [JsonPropertyName("ticketPriorityStatus")]
// public string? TicketPriorityStatus { get; set; }
// [JsonPropertyName("ticketTransferDatetime")]
// public DateTime? TicketTransferDatetime { get; set; }
// [JsonPropertyName("ticketTransferBy")]
// public string? TicketTransferBy { get; set; }
// [JsonPropertyName("ticketTransferTo")]
// public string? TicketTransferTo { get; set; }
