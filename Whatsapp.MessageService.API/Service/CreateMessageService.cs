//
// using MongoDB.Driver;
// using Whatsapp.MessageService.API.Entity;
// using Whatsapp.MessageService.API.Interface;
// using Whatsapp.MessageService.API.Model;
//
// namespace Whatsapp.MessageService.API.Service;
//
// public class CreateMessageService( IWhatsappDbContext whatsappDbContext) : ICreateMessageService
// {
//     public async Task<string> MessageRequest(MessageRequest messageRequest)
//     {
//         try
//         {
//
//
//         var ticketDetail = whatsappDbContext.CrmSupportTicket.AsQueryable()
//             .FirstOrDefault(x => x.TicketId == messageRequest.TicketId);
//         var activityDetail = whatsappDbContext.CrmMstSupportActivityType.AsQueryable().FirstOrDefault(x => x.SupportTypeId==ticketDetail.LastActivityTypeId);
//         var contactDetail = whatsappDbContext.CrmMstContactBook.AsQueryable().FirstOrDefault(x => ticketDetail != null && x.ContactBookId==ticketDetail.ContactBookId);
//         var executiveNameName = whatsappDbContext.MstSystemUserEntity
//             .AsQueryable().FirstOrDefault(x => x.UserId == ticketDetail.LastActivityById)
//             ?.FirstName;
//         string personName = string.Empty;
//         if (contactDetail != null)
//         {
//             if (contactDetail.OrganizationName!=null)
//             {
//                 personName = contactDetail.OrganizationName;
//             }
//             else if (contactDetail.ContactPersonName!=null)
//             {
//                 personName = contactDetail.ContactPersonName;
//             }
//             else
//             {
//                 personName = "User";
//             }
//         }
//         MessageValidation(activityDetail.WhatsappTemplateId, personName, ticketDetail.UserTicketCode, executiveNameName,
//             messageRequest.CommunicationDetail, "",ticketDetail.TicketId);
//         return "demo";
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e);
//             throw;
//         }
//     }
//
//
// public void MessageValidation(string _templateName, string _customerName, string smsticketnumber, string smsexecutivename,  string _mobileNo, string phoneNoId,string ticketId)
//         {
//             int _messageStatus = 1;
//
//             string _mobileFilterStattus = _mobileNo.Substring(0, 1);
//             if (_mobileFilterStattus != "5")
//             {
//                 string[] strs = { "01", "12", "17", "22" };
//                 _mobileFilterStattus = _mobileNo.Substring(0, 2);
//                 if (!strs.Contains(_mobileFilterStattus))
//                 {
//                     SendMessage(_templateName, _customerName, smsticketnumber, _mobileNo, "", "en",ticketId);
//                 }
//             }
//         }
//       public async Task<string> SendMessage(string _templateName, string param1, string param2, string _mobileNo, string phoneNoId, string language,string ticketId)
//       {
//           _mobileNo = "7020700069";
//             string _status = "0";
//             //Template
//             try
//             {
//
//                 List<Parameter> objpm = new List<Parameter>();
//                 objpm.Add(new Parameter { type = "text", text = param1 });
//                 objpm.Add(new Parameter { type = "text", text = param2+" "+DateTime.Now.ToString("dd MMMM yyyy hh:mm:ss") });
//                 objpm.Add(new Parameter { type = "text", text = "You" });
//                 if (_templateName == "ivr_new_notassigned_1")
//                 {
//                     objpm.Add(new Parameter { type = "text", text = "in a while" });
//                     // objpm.Add(new Parameter { type = "text", text = param4 });
//                 }
//                 Language lon = new Language
//                 {
//                     code = language
//                 };
//                 List<Component> objcomp = new List<Component>();
//                 if (param2 != "")
//                 {
//                     Component comp = new Component
//                     {
//                         type = "body",
//                         parameters = objpm
//                     };
//                     objcomp.Add(comp);
//                 }
//                 else
//                 {
//                     Component comp = new Component
//                     {
//                         type = "body",
//                         //parameters = objpm
//                     };
//                     objcomp.Add(comp);
//                 }
//
//                 Template temp = new Template
//                 {
//                     name = _templateName,
//                     language = lon,
//                     components = objcomp
//                 };
//                 Root obg = new Root
//                 {
//                     messaging_product = "whatsapp",
//                     to = "91" + _mobileNo,
//                     type = "template",
//                     template = temp
//                 };
//                 string _message = Newtonsoft.Json.JsonConvert.SerializeObject(obg);
//                 var client = new HttpClient();
//                 var request = new HttpRequestMessage(HttpMethod.Post, "https://graph.facebook.com/v19.0/115618011446674/messages");
//                 request.Headers.Add("Authorization", "Bearer EAAJgqZBYwo4MBAOCqUS6mB4QLZCO4TuNFAIXRpJuXblGMhZCEcUihj69boNfherrifwNAyPi2WX7K0TXYYTVqrpSt67kHwU6Q9hcLCcZBwBwjgCoPt5zg8gwg76f7dLBVYdfaV4O67ZCGWQPBrRaPJORPZAZAKrA5JyxXeXF4v0iMafA0YZA0nTV");
//                 var content = new StringContent(_message, null, "application/json");
//                 request.Content = content;
//                 var response = await client.SendAsync(request);
//                 response.EnsureSuccessStatusCode();
//                 _status = "1";
//                 var filterCommunicationType = Builders<CrmCommunicationScheduleEntity>.Filter
//                     .Eq(x => x.TicketId,ticketId);
//                 var updateCommunicationType = Builders<CrmCommunicationScheduleEntity>.Update
//                     .Set(x => x.ScheduleStatus, "MESSAGE_SEND")
//                     .Set(x => x.ScheduleCompletedDate, DateTime.Now);
//                 await whatsappDbContext.CrmCommunicationScheduleEntity.UpdateOneAsync(filterCommunicationType,
//                     updateCommunicationType);
//             }
//             catch (Exception ex)
//             {
//                 _status = "0";
//             }
//             return _status;
//         }
// }
// public class Parameter
// {
//     public string? type { get; set; }
//     public string? text { get; set; }
// }
// public class Language
// {
//     public string? code { get; set; }
// }
// public class Component
// {
//     public string? type { get; set; }
//     public List<Parameter>? parameters { get; set; }
// }
// public class Template
// {
//     public string? name { get; set; }
//     public Language? language { get; set; }
//     public List<Component>? components { get; set; }
// }
// public class Root
// {
//     public string? messaging_product { get; set; }
//     public string? to { get; set; }
//     public string? type { get; set; }
//     public Template? template { get; set; }
// }


using MongoDB.Driver;
using Whatsapp.MessageService.API.Entity;
using Whatsapp.MessageService.API.Interface;
using Whatsapp.MessageService.API.Model;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Whatsapp.MessageService.API.Service
{
    public class CreateMessageService : ICreateMessageService
    {
        private readonly IWhatsappDbContext _whatsappDbContext;

        public CreateMessageService(IWhatsappDbContext whatsappDbContext)
        {
            _whatsappDbContext = whatsappDbContext;
        }

        public async Task<string> MessageRequest(MessageRequest messageRequest)
        {
            
            try
            {
                var filterBuilder = Builders<CrmCommunicationScheduleEntity>.Filter;
                var deleteFilter = filterBuilder.Eq(x => x.TicketId, messageRequest.TicketId);
                var deleteResult = await _whatsappDbContext.CrmCommunicationScheduleEntity
                    .DeleteOneAsync(deleteFilter);
               
                var ticketDetail = await _whatsappDbContext.CrmSupportTicket
                    .Find(x => x.TicketId == messageRequest.TicketId)
                    .FirstOrDefaultAsync();

                if (ticketDetail == null)
                {
                    return "Ticket not found";
                }
                var activityDetail = await _whatsappDbContext.CrmMstSupportActivityType
                    .Find(x => x.SupportTypeId == ticketDetail.LastActivityTypeId)
                    .FirstOrDefaultAsync();

                if (activityDetail?.WhatsappTemplateId == null)
                {
                    return "Ticket not found";
                }


                var contactDetail = await _whatsappDbContext.CrmMstContactBook
                    .Find(x => x.ContactBookId == ticketDetail.ContactBookId)
                    .FirstOrDefaultAsync();

                var executiveName = await _whatsappDbContext.MstSystemUserEntity
                    .Find(x => x.UserId == ticketDetail.LastActivityById)
                    .Project(x => x.FirstName)
                    .FirstOrDefaultAsync();
              
                string personName = contactDetail?.OrganizationName ?? contactDetail?.ContactPersonName ?? "User";
               
              
                MessageValidation(activityDetail?.WhatsappTemplateId, personName, ticketDetail.UserTicketCode, executiveName,
                    messageRequest.CommunicationDetail, "", ticketDetail.TicketId,ticketDetail.CreatedOn);

                return "demo";
            }
            catch (Exception e)
            {
                var filterBuilder = Builders<CrmCommunicationScheduleEntity>.Filter;
                var deleteFilter = filterBuilder.Eq(x => x.TicketId, messageRequest.TicketId);
                var deleteResult = await _whatsappDbContext.CrmCommunicationScheduleEntity
                    .DeleteOneAsync(deleteFilter);
                Console.WriteLine(e);
                throw;
            }
        }

        private void MessageValidation(string templateName, string customerName, string ticketNumber, string executiveName, string mobileNo, string phoneNoId, string ticketId,DateTime ticketDateTime)
        {
            if (mobileNo.StartsWith("5"))
            {
                return;
            }

            var validPrefixes = new[] { "01", "12", "17", "22" };
            if (!validPrefixes.Any(prefix => mobileNo.StartsWith(prefix)))
            {
                SendMessage(templateName, customerName, ticketNumber, mobileNo, "", "en", ticketId,executiveName,ticketDateTime);
            }
        }

        private async Task<string> SendMessage(string templateName, string param1, string param2, string mobileNo, string phoneNoId, string language, string ticketId,string executiveName,DateTime ticketDateTime)
        {
           // mobileNo = "7020700069";
            string status = "0";

            try
            {
                var istTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                var istDateTime = TimeZoneInfo.ConvertTimeFromUtc(ticketDateTime, istTimeZone);
                var _executiveName = executiveName is "IVR" or "WhatsApp" ? "You" : executiveName;
                List<Parameter> parameters;
                if (templateName == "ivr_new_notassigned_1")
                {
                    parameters = new List<Parameter>
                    {
                        new Parameter { type = "text", text = $"{param2} {istDateTime:MMMM dd yyyy hh:mm:ss}" },
                        new Parameter { type = "text", text = "shortly"  }
                    };

                    templateName = "avinya_notassigned_2024";
                    sendFinancialYearMessage("en", mobileNo);
                }
                else
                {
                    parameters = new List<Parameter>
                    {
                        new Parameter { type = "text", text = param1 },
                        new Parameter { type = "text", text = $"{param2} {istDateTime:MMMM dd yyyy hh:mm:ss}" },
                        new Parameter { type = "text", text = _executiveName }
                    };
                }

                var template = new Template
                {
                    name = templateName,
                    language = new Language { code = language },
                    components = new List<Component>
                    {
                        new Component { type = "body", parameters = parameters }
                    }
                };

                var message = new Root
                {
                    messaging_product = "whatsapp",
                    to = $"91{mobileNo}",
                    type = "template",
                    template = template
                };

                var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Post, "https://graph.facebook.com/v19.0/115618011446674/messages")
                {
                    Headers = { { "Authorization", "Bearer EAAJgqZBYwo4MBAOCqUS6mB4QLZCO4TuNFAIXRpJuXblGMhZCEcUihj69boNfherrifwNAyPi2WX7K0TXYYTVqrpSt67kHwU6Q9hcLCcZBwBwjgCoPt5zg8gwg76f7dLBVYdfaV4O67ZCGWQPBrRaPJORPZAZAKrA5JyxXeXF4v0iMafA0YZA0nTV" } },
                    Content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(message), null, "application/json")
                };

                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                status = "1";

                var filter = Builders<CrmCommunicationScheduleEntity>.Filter.Eq(x => x.TicketId, ticketId);
                var update = Builders<CrmCommunicationScheduleEntity>.Update
                    .Set(x => x.ScheduleStatus, "MESSAGE_SEND")
                    .Set(x => x.ScheduleCompletedDate, DateTime.Now);

                await _whatsappDbContext.CrmCommunicationScheduleEntity.UpdateOneAsync(filter, update);
            }
            catch (Exception ex)
            {
                status = "0";
            }

            return status;
        }
        
        public async Task<string> sendFinancialYearMessage(string lanCode,string mobileNo)
        {
            try
            {
                Language lonn = new Language
                {
                    code = lanCode
                };
                Template temp = new Template
                {
                    name = "creating_new_financial_year",
                    language = lonn,

                };
                Root obg = new Root
                {
                    messaging_product = "whatsapp",
                    to = "91" + mobileNo,
                    type = "template",
                    template = temp
                };
                string _message = Newtonsoft.Json.JsonConvert.SerializeObject(obg);
                var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Post, "https://graph.facebook.com/v19.0/115618011446674/messages");
                request.Headers.Add("Authorization", "Bearer EAAJgqZBYwo4MBAOCqUS6mB4QLZCO4TuNFAIXRpJuXblGMhZCEcUihj69boNfherrifwNAyPi2WX7K0TXYYTVqrpSt67kHwU6Q9hcLCcZBwBwjgCoPt5zg8gwg76f7dLBVYdfaV4O67ZCGWQPBrRaPJORPZAZAKrA5JyxXeXF4v0iMafA0YZA0nTV");

                var content = new StringContent(_message, null, "application/json");
                request.Content = content;
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                return "OK";
            }
            catch(Exception ex)
            {
                return "ERROR";
            }


        }
        
    }

    public class Parameter
    {
        public string? type { get; set; }
        public string? text { get; set; }
    }

    public class Language
    {
        public string? code { get; set; }
    }

    public class Component
    {
        public string? type { get; set; }
        public List<Parameter>? parameters { get; set; }
    }

    public class Template
    {
        public string? name { get; set; }
        public Language? language { get; set; }
        public List<Component>? components { get; set; }
    }

    public class Root
    {
        public string? messaging_product { get; set; }
        public string? to { get; set; }
        public string? type { get; set; }
        public Template? template { get; set; }
    }
}
