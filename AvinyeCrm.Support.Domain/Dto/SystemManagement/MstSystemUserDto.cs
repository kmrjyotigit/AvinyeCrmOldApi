

using System.Text.Json.Serialization;

namespace AvinyeCrm.Support.Domain.Dto.SystemManagement;

public class MstSystemUserDto
{
    [JsonPropertyName("userId")]
    public string? UserId { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("roleCode")]
    public string? RoleCode { get; set; }
    [JsonPropertyName("mobileNo")]
    public string? MobileNo { get; set; }
    [JsonPropertyName("emailId")]
    public string? EmailId { get; set; }
    [JsonPropertyName("iSActive")]
    public string? IsActive { get; set; }
}
public class MstSystemUserAutoCompDto
{
    [JsonPropertyName("userId")]
    public string? UserId { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}
public class UserSessionDetailDto
{
    [JsonPropertyName("sessionId")]
    public string? SessionId { get; set; }
    [JsonPropertyName("sessionToken")]
    public string?SessionToken { get; set; }
    [JsonPropertyName("profileName")]
    public string?ProfileName { get; set; }
    [JsonPropertyName("userId")]
    public string?UserId { get; set; }
    [JsonPropertyName("loginStatus")]
    public string?LoginStatus { get; set; }
    [JsonPropertyName("ticketAllotmentMode")]
    public string?TicketAllotmentMode { get; set; }
    [JsonPropertyName("newTicketStatus")]
    public string?NewTicketStatus { get; set; }
}

public class UserDashboardHeader
{
    [JsonPropertyName("name")]
    public string?Name { get; set; }
    [JsonPropertyName("mobileNo")]
    public string?MobileNo { get; set; }
    [JsonPropertyName("emailId")]
    public string?EmailId { get; set; }
}

public class MyDashboardCounter
{
    public List<MyDashboardTicketStatusWiseCounter>? MyDashboardTicketStatusWiseCounter { get; set; }
    public List<DashboardTicketStatusWiseCounter>? DashboardTicketStatusWiseCounter { get; set; }
}
public class MyDashboardTicketStatusWiseCounter
{
    [JsonPropertyName("statueName")]
    public string?StatueName { get; set; }
    [JsonPropertyName("counter")] public int? Counter { get; set; } = 0;

}
public class DashboardTicketStatusWiseCounter
{
    [JsonPropertyName("statueName")]
    public string?StatueName { get; set; }
    [JsonPropertyName("counter")] public int? Counter { get; set; } = 0;

}

public class MyDailyWorkLogDetail
{
    [JsonPropertyName("ticketNo")]
    public string?TicketNo { get; set; }
    [JsonPropertyName("workStartTime")]
    public DateTime?WorkStartTime { get; set; }
    [JsonPropertyName("workEndTime")]
    public DateTime?WorkEndTime { get; set; }
    [JsonPropertyName("startTicketStatus")]
    public string?StartTicketStatus { get; set; }
    [JsonPropertyName("startTicketActivityType")]
    public string?StartTicketActivityType { get; set; }
    [JsonPropertyName("endTicketStatus")]
    public string?EndTicketStatus { get; set; }
    [JsonPropertyName("endTicketActivityType")]
    public string?EndTicketActivityType { get; set; }
    [JsonPropertyName("startActivityStatus")]
    public string?StartActivityStatus { get; set; }
    [JsonPropertyName("startActivityType")]
    public string?StartActivityType { get; set; }
    [JsonPropertyName("endActivityStatus")]
    public string?EndActivityStatus { get; set; }
    [JsonPropertyName("endActivityType")]
    public string?EndActivityType { get; set; }
}
